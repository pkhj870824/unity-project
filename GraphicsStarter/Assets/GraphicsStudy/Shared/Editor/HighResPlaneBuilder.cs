using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace GraphicsStudy.Tools.Editor
{
    public class HighResPlaneBuilder : EditorWindow
    {
        private const string OutDir = "Assets/Meshes";

        private int _subdivisions = 100;
        private float _size = 10f;
        private string _assetName = "SubdividedPlane";

        [MenuItem("Tools/Graphics Study/Meshes/High-Res Plane...", priority = 1170)]
        private static void Open()
        {
            var window = GetWindow<HighResPlaneBuilder>(true, "High-Res Plane", true);
            window.minSize = new Vector2(360, 230);
            window.Show();
        }

        private void OnGUI()
        {
            EditorGUILayout.HelpBox(
                "기본 Plane(한 변 11정점)은 사인파가 각져 보입니다.\n"
                    + "한 주기당 정점 8~10개 이상이 되도록 분할 수를 키우세요.\n"
                    + "치수는 기본 Plane 과 동일(10×10)이라 같은 Frequency 로 부드러워집니다.",
                MessageType.Info
            );

            _subdivisions = Mathf.Clamp(EditorGUILayout.IntField("분할 수 (한 변)", _subdivisions), 1, 1000);
            _size = Mathf.Max(0.0001f, EditorGUILayout.FloatField("한 변 길이 (유닛)", _size));
            _assetName = EditorGUILayout.TextField("에셋 이름", _assetName);

            int verts = (_subdivisions + 1) * (_subdivisions + 1);
            int tris = _subdivisions * _subdivisions * 2;
            EditorGUILayout.LabelField(
                "정점 / 삼각형",
                $"{verts:N0} 정점 · {tris:N0} 삼각형" + (verts > 65535 ? "  (32-bit 인덱스)" : "")
            );

            EditorGUILayout.Space();

            if (GUILayout.Button("메시 에셋 생성", GUILayout.Height(28)))
                CreateAsset();

            using (new EditorGUI.DisabledScope(!HasMeshFilterSelection()))
            {
                if (GUILayout.Button("생성 + 선택 오브젝트에 적용"))
                    CreateAndAssign();
            }
        }

        private string AssetPath => $"{OutDir}/{_assetName}_{_subdivisions}.asset";

        private Mesh CreateAsset()
        {
            EnsureFolder();

            Mesh built = Build(_subdivisions, _size);
            built.name = $"{_assetName}_{_subdivisions}";

            string path = AssetPath;
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            Mesh result;
            if (existing != null)
            {
                existing.Clear();
                EditorUtility.CopySerialized(built, existing);
                result = existing;
                Object.DestroyImmediate(built);
            }
            else
            {
                AssetDatabase.CreateAsset(built, path);
                result = built;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(path);
            EditorGUIUtility.PingObject(result);
            Selection.activeObject = result;
            Debug.Log($"[HighResPlaneBuilder] 생성: {path} ({result.vertexCount:N0} 정점)");
            return result;
        }

        private void CreateAndAssign()
        {
            Mesh mesh = CreateAsset();
            int count = 0;
            foreach (var go in Selection.gameObjects)
            {
                var mf = go.GetComponent<MeshFilter>();
                if (mf == null)
                    continue;
                Undo.RecordObject(mf, "Assign High-Res Plane");
                mf.sharedMesh = mesh;
                count++;
            }
            Debug.Log($"[HighResPlaneBuilder] {count}개 MeshFilter 에 적용");
        }

        private static bool HasMeshFilterSelection()
        {
            foreach (var go in Selection.gameObjects)
                if (go.GetComponent<MeshFilter>() != null)
                    return true;
            return false;
        }

        private static void EnsureFolder()
        {
            if (!AssetDatabase.IsValidFolder(OutDir))
                AssetDatabase.CreateFolder("Assets", "Meshes");
        }

        public static Mesh Build(int subdivisions, float size)
        {
            subdivisions = Mathf.Clamp(subdivisions, 1, 1000);
            int w = subdivisions + 1;
            float step = size / subdivisions;
            float half = size * 0.5f;

            var verts = new Vector3[w * w];
            var normals = new Vector3[w * w];
            var tangents = new Vector4[w * w];
            var uvs = new Vector2[w * w];

            for (int z = 0; z < w; z++)
            {
                for (int x = 0; x < w; x++)
                {
                    int i = z * w + x;
                    verts[i] = new Vector3(x * step - half, 0f, z * step - half);
                    normals[i] = Vector3.up;
                    tangents[i] = new Vector4(1f, 0f, 0f, -1f);
                    uvs[i] = new Vector2((float)x / subdivisions, (float)z / subdivisions);
                }
            }

            var tris = new int[subdivisions * subdivisions * 6];
            int t = 0;
            for (int z = 0; z < subdivisions; z++)
            {
                for (int x = 0; x < subdivisions; x++)
                {
                    int v00 = z * w + x;
                    int v01 = v00 + w;
                    int v10 = v00 + 1;
                    int v11 = v00 + w + 1;

                    tris[t++] = v00;
                    tris[t++] = v01;
                    tris[t++] = v10;

                    tris[t++] = v10;
                    tris[t++] = v01;
                    tris[t++] = v11;
                }
            }

            var mesh = new Mesh { name = "SubdividedPlane" };
            if (verts.Length > 65535)
                mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetTangents(tangents);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
