using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Rendering;

namespace Hourmorrow.Temple.Editor
{
    [ScriptedImporter(1, "hmregion")]
    public sealed class TempleRegionImporter : ScriptedImporter
    {
        // 36 bytes per vertex. Normal.w stores baked sky visibility. The color is square-root encoded.
        static readonly VertexAttributeDescriptor[] Layout = {
            new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
            new(VertexAttribute.Normal, VertexAttributeFormat.Float16, 4),
            new(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
            new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float16, 4),
            new(VertexAttribute.TexCoord1, VertexAttributeFormat.UNorm8, 4)
        };

        public override void OnImportAsset(AssetImportContext ctx)
        {
            using var file = File.OpenRead(ctx.assetPath);
            using var data = new BinaryReader(new GZipStream(file, CompressionMode.Decompress));
            if (data.ReadUInt32() != 0x32344d48 || data.ReadInt32()!=1)
                throw new InvalidDataException("Unrecognized Hourmorrow mesh header");
            int pieces = data.ReadInt32();
            if (pieces<=0 || pieces>256) throw new InvalidDataException();
            const MeshUpdateFlags flags = MeshUpdateFlags.DontRecalculateBounds;
            for (int i=0; i<pieces; ++i)
            {
                string tag = Encoding.ASCII.GetString(data.ReadBytes(data.ReadByte()));
                int nv=data.ReadInt32(), ni=data.ReadInt32();
                if(nv<=0||nv>3000000||ni<=0||ni>9000000||ni%3!=0)throw new InvalidDataException(tag);
                byte[] vertices=data.ReadBytes(36*nv);
                byte[] indices=data.ReadBytes(4*ni);
                if(vertices.Length!=36*nv||indices.Length!=4*ni)throw new EndOfStreamException(tag);
                var mesh=new Mesh { name=tag };
                mesh.SetVertexBufferParams(nv, Layout);
                if(mesh.GetVertexBufferStride(0)!=36) throw new InvalidDataException("Vertex format mismatch");
                mesh.SetVertexBufferData(vertices,0,0,vertices.Length,0,flags);
                mesh.SetIndexBufferParams(ni,IndexFormat.UInt32);
                var triangles=new int[ni];
                Buffer.BlockCopy(indices,0,triangles,0,indices.Length);
                for(int j=0;j<ni;j++)
                    if((uint)triangles[j]>=nv)throw new InvalidDataException(tag+" invalid index");
                mesh.SetIndexBufferData(triangles,0,0,ni,flags);
                mesh.subMeshCount=1;
                mesh.SetSubMesh(0,new SubMeshDescriptor(0,ni,MeshTopology.Triangles));
                mesh.RecalculateBounds();
                var bounds=mesh.bounds;
                bounds.Expand(.14f);
                mesh.bounds=bounds;
                mesh.UploadMeshData(true);
                ctx.AddObjectToAsset(tag,mesh);
                if (i==0)ctx.SetMainObject(mesh);
            }
            if (data.BaseStream.ReadByte()!=-1)throw new InvalidDataException("Unexpected trailing data");
        }
    }
}
