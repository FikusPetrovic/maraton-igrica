using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaratonIgrica.Skripte
{
    internal static class UnshadeModels
    {
        //imma be real prekopirao sam od ai-a
        public static void SetUnshaded(Node root, bool unshaded = true)
        {
            if (root is MeshInstance3D meshInstance && meshInstance.Mesh != null)
            {
                int surfaceCount = meshInstance.Mesh.GetSurfaceCount();
                for (int i = 0; i < surfaceCount; i++)
                {
                    // Prefer surface override material if present, otherwise fall back to mesh surface material
                    Material? mat = meshInstance.GetSurfaceOverrideMaterial(i)
                        ?? meshInstance.Mesh.SurfaceGetMaterial(i);

                    if (mat is BaseMaterial3D baseMat)
                    {
                        // Duplicate so changing one model does not alter shared materials on other models
                        BaseMaterial3D copy = (BaseMaterial3D)baseMat.Duplicate();
                        copy.ShadingMode = unshaded
                            ? BaseMaterial3D.ShadingModeEnum.Unshaded
                            : BaseMaterial3D.ShadingModeEnum.PerPixel;
                        meshInstance.SetSurfaceOverrideMaterial(i, copy);
                    }
                }
            }

            foreach (Node child in root.GetChildren())
            {
                SetUnshaded(child, unshaded);
            }
        }
    }
}
