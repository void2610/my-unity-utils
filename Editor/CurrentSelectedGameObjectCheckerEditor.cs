using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Void2610.UnityTemplate.Editor
{
    /// <summary>
    /// 選択中の GameObject をインスペクターに出す。
    /// 部品のフィールドに持たせると、View のフィールドから要素の名前を決める noema が、選ばれた要素をこの部品のものと取り違える
    /// </summary>
    [CustomEditor(typeof(CurrentSelectedGameObjectChecker))]
    public class CurrentSelectedGameObjectCheckerEditor : UnityEditor.Editor
    {
        public override bool RequiresConstantRepaint() => EditorApplication.isPlaying;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var eventSystem = EventSystem.current;
            EditorGUILayout.ObjectField(L10n.Tr("Target Object"), eventSystem ? eventSystem.currentSelectedGameObject : null, typeof(GameObject), true);
        }
    }
}
