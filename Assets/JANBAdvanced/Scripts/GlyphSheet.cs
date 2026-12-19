using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Starlight
{
    // Bake glyphs once so IMGUI never depends on platform fonts or dynamic atlas eviction.
    internal sealed class GlyphSheet
    {
        readonly Texture2D sheet;
        readonly Dictionary<char, (Rect uv, float advance)> glyphs = new();
        const int Cell = 56, Columns = 24, Em = 40;

        internal GlyphSheet()
        {
            using var stream = new MemoryStream(Resources.Load<TextAsset>("StarlightGlyphs").bytes);
            using var reader = new BinaryReader(stream);
            int count = reader.ReadUInt16();
            int rows = (count+Columns-1)/Columns;
            for(int i=0;i<count;i++)
            {
                var uv = new Rect((i%Columns)/(float)Columns, 1-(i/Columns+1f)/rows,
                                  1f/Columns, 1f/rows);
                glyphs.Add((char)reader.ReadUInt16(), (uv, reader.ReadSingle()));
            }
            sheet = new Texture2D(2,2,TextureFormat.RGBA32,false);
            if(!sheet.LoadImage(reader.ReadBytes((int)(stream.Length-stream.Position)),true))
                throw new InvalidDataException("StarlightGlyphs");
            sheet.wrapMode = TextureWrapMode.Clamp;
            sheet.filterMode = FilterMode.Bilinear;
        }

        public void Release() => UnityEngine.Object.Destroy(sheet);

        public void Draw(float x,float y,float width,string label,int size,Color color,bool centered)
        {
            if(Event.current.type!=EventType.Repaint || string.IsNullOrEmpty(label)) return;
            float units=0;
            var fallback=glyphs['?'];
            foreach(char ch in label)
                units+=glyphs.TryGetValue(ch,out var g)?g.advance:fallback.advance;
            float scale=Mathf.Min((float)size/Em,width/Mathf.Max(1,units));
            if(centered) x+=(width-units*scale)*.5f;
            float dim=Cell*scale;
            y+=size*.8f-dim*.5f;
            var previous=GUI.color;
            GUI.color=color;
            foreach(char ch in label)
            {
                var g=glyphs.TryGetValue(ch,out var found)?found:fallback;
                float step=scale*g.advance;
                if(!char.IsWhiteSpace(ch))
                    GUI.DrawTextureWithTexCoords(new Rect(x+(step-dim)*.5f,y,dim,dim),sheet,g.uv,true);
                x+=step;
            }
            GUI.color=previous;
        }
    }
}
