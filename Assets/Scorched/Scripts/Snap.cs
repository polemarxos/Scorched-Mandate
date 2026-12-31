using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;

namespace Scorched
{
    /// <summary>
    /// Writes a whole battle into bytes and back: every field of every object that hangs from it.
    /// Countries and maps are written by name only. No Unity in here, so the balance tool checks that a loaded battle goes on exactly like the saved one.
    /// </summary>
    public class Snap
    {
        const BindingFlags BF = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        static readonly Dictionary<Type, FieldInfo[]> fields = new Dictionary<Type, FieldInfo[]>();
        static FieldInfo[] F(Type t)
        {
            if (fields.TryGetValue(t, out var f)) return f; var l = new List<FieldInfo>(); foreach (var q in t.GetFields(BF)) if (!q.IsNotSerialized && !typeof(Delegate).IsAssignableFrom(q.FieldType)) l.Add(q); l.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name)); return fields[t] = l.ToArray();
        }
        /// <summary>Changes when the rules get other fields; then old battles cannot be read any more.</summary>
        public static int Format()
        {
            uint h = 2166136261; var seen = new HashSet<Type>(); void Add(string s) { foreach (char c in s) h = (h ^ c) * 16777619; }
            void Walk(Type t) { if (t.IsArray) { Walk(t.GetElementType()); return; } if (t.IsGenericType) foreach (var a in t.GetGenericArguments()) Walk(a); if (t.IsPrimitive || t.IsEnum || t == typeof(string) || t.Namespace != "Scorched" || !seen.Add(t)) return; foreach (var f in F(t)) { Add(f.Name); Add(f.FieldType.Name); Walk(f.FieldType); } }
            Walk(typeof(Sim)); Walk(typeof(AI)); return (int)h;
        }

        readonly Dictionary<object, int> ids = new Dictionary<object, int>(new Same()); readonly List<object> objs = new List<object>(); BinaryWriter w; BinaryReader r;
        class Same : IEqualityComparer<object> { bool IEqualityComparer<object>.Equals(object a, object b) => ReferenceEquals(a, b); int IEqualityComparer<object>.GetHashCode(object o) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o); }

        public static byte[] Save(Sim s, List<AI> ai) { var m = new MemoryStream(); var q = new Snap { w = new BinaryWriter(m) }; q.Put(s, typeof(Sim)); q.Put(ai, typeof(List<AI>)); q.w.Flush(); return m.ToArray(); }
        public static Sim Load(byte[] b, out List<AI> ai) { var q = new Snap { r = new BinaryReader(new MemoryStream(b)) }; var s = (Sim)q.Get(typeof(Sim)); ai = (List<AI>)q.Get(typeof(List<AI>)); s.Wake(); return s; }

        void Put(object o, Type t)
        {
            if (t.IsPrimitive) { Prim(o, t); return; } if (t.IsEnum) { w.Write(Convert.ToInt32(o)); return; }
            if (t == typeof(string)) { w.Write(o != null); if (o != null) w.Write((string)o); return; }
            if (t == typeof(MapDef)) { w.Write(((MapDef)o).id); return; } if (t == typeof(Nat)) { w.Write(((Nat)o).id); w.Write((byte)((Nat)o).doc); return; }
            if (t.IsValueType) { foreach (var f in F(t)) Put(f.GetValue(o), f.FieldType); return; }
            if (o == null) { w.Write(0); return; } if (ids.TryGetValue(o, out int id)) { w.Write(id); return; } id = ids.Count + 1; ids[o] = id; w.Write(id);
            if (t.IsArray)
            {
                var a = (Array)o; var e = t.GetElementType(); w.Write(a.Length); if (e.IsPrimitive) { var raw = new byte[Buffer.ByteLength(a)]; Buffer.BlockCopy(a, 0, raw, 0, raw.Length); w.Write(raw.Length); w.Write(raw); } else foreach (var x in a) Put(x, e); return;
            }
            if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>)) { var l = (IList)o; var e = t.GetGenericArguments()[0]; w.Write(l.Count); foreach (var x in l) Put(x, e); return; }
            if (t.IsGenericType && (t.GetGenericTypeDefinition() == typeof(Dictionary<,>) || t.GetGenericTypeDefinition() == typeof(SortedDictionary<,>))) { var d = (IDictionary)o; var g = t.GetGenericArguments(); w.Write(d.Count); foreach (DictionaryEntry x in d) { Put(x.Key, g[0]); Put(x.Value, g[1]); } return; }
            foreach (var f in F(t)) Put(f.GetValue(o), f.FieldType);
        }
        object Get(Type t)
        {
            if (t.IsPrimitive) return Prim(t); if (t.IsEnum) return Enum.ToObject(t, r.ReadInt32()); if (t == typeof(string)) return r.ReadBoolean() ? r.ReadString() : null;
            if (t == typeof(MapDef)) return MapDef.Of(r.ReadString()); if (t == typeof(Nat)) { var n = Data.NatOf(r.ReadString()); return Docs.Get(n, r.ReadByte()); }
            if (t.IsValueType) { var v = FormatterServices.GetUninitializedObject(t); foreach (var f in F(t)) f.SetValue(v, Get(f.FieldType)); return v; }
            int id = r.ReadInt32(); if (id == 0) return null; if (id <= objs.Count) return objs[id - 1];
            if (t.IsArray)
            {
                int n = r.ReadInt32(); var e = t.GetElementType(); var a = Array.CreateInstance(e, n); objs.Add(a); if (e.IsPrimitive) { int len = r.ReadInt32(); Buffer.BlockCopy(r.ReadBytes(len), 0, a, 0, len); } else for (int i = 0; i < n; i++) a.SetValue(Get(e), i); return a;
            }
            if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>)) { var l = (IList)Activator.CreateInstance(t); objs.Add(l); var e = t.GetGenericArguments()[0]; int n = r.ReadInt32(); for (int i = 0; i < n; i++) l.Add(Get(e)); return l; }
            if (t.IsGenericType && (t.GetGenericTypeDefinition() == typeof(Dictionary<,>) || t.GetGenericTypeDefinition() == typeof(SortedDictionary<,>))) { var d = (IDictionary)Activator.CreateInstance(t); objs.Add(d); var g = t.GetGenericArguments(); int n = r.ReadInt32(); for (int i = 0; i < n; i++) { var k = Get(g[0]); d[k] = Get(g[1]); } return d; }
            var o = FormatterServices.GetUninitializedObject(t); objs.Add(o); foreach (var f in F(t)) f.SetValue(o, Get(f.FieldType)); return o;
        }
        void Prim(object o, Type t)
        {
            if (t == typeof(float)) w.Write((float)o); else if (t == typeof(int)) w.Write((int)o); else if (t == typeof(bool)) w.Write((bool)o); else if (t == typeof(byte)) w.Write((byte)o); else if (t == typeof(uint)) w.Write((uint)o); else if (t == typeof(ushort)) w.Write((ushort)o); else if (t == typeof(double)) w.Write((double)o); else if (t == typeof(long)) w.Write((long)o); else throw new NotSupportedException(t.Name);
        }
        object Prim(Type t)
        {
            if (t == typeof(float)) return r.ReadSingle(); if (t == typeof(int)) return r.ReadInt32(); if (t == typeof(bool)) return r.ReadBoolean(); if (t == typeof(byte)) return r.ReadByte(); if (t == typeof(uint)) return r.ReadUInt32(); if (t == typeof(ushort)) return r.ReadUInt16(); if (t == typeof(double)) return r.ReadDouble(); if (t == typeof(long)) return r.ReadInt64(); throw new NotSupportedException(t.Name);
        }
    }
}
