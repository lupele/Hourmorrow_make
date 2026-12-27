using System;
using System.IO;
using System.IO.Compression;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace Hourmorrow.Temple.Editor
{
    [ScriptedImporter(1, "hmlight")]
    public sealed class TempleLightImporter : ScriptedImporter
    {
        public override void OnImportAsset(AssetImportContext ctx)
        {
            using var file=File.OpenRead(ctx.assetPath);
            using var data=new BinaryReader(new GZipStream(file,CompressionMode.Decompress));
            if (data.ReadUInt32()!=0x32344d48) throw new InvalidDataException();
            int size=data.ReadInt32(), channels=data.ReadInt32();
            if(size<=0||size>4096||(channels!=1&&channels!=2))throw new InvalidDataException();
            byte[] pixels=data.ReadBytes(size*size*2);
            if(pixels.Length!=size*size*2)throw new EndOfStreamException();
            // Scanlines delta-encode the 16-bit sun depth or two 8-bit ground factors separately.
            for(int row=0;row<size;++row)
            {
                int x=0,y=0,start=row*size*2,end=start+size*2;
                for(int i=start;i<end;i+=2)
                {
                    x+=pixels[i];
                    y+=pixels[i+1];
                    pixels[i]=unchecked((byte)x);
                    pixels[i+1]=unchecked((byte)(y+(channels==1?x>>8:0)));
                }
            }
            var tex=new Texture2D(size,size,channels==1?TextureFormat.R16:TextureFormat.RG16,false,true)
            {
                name=Path.GetFileNameWithoutExtension(ctx.assetPath),
                wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear,anisoLevel=1
            };
            tex.LoadRawTextureData(pixels);
            tex.Apply(false,true);
            ctx.AddObjectToAsset("light",tex);
            ctx.SetMainObject(tex);
        }
    }
}
