using System.Collections.Generic;
using ConvoyPrototype.Editor.Guards;
using NUnit.Framework;

namespace ConvoyPrototype.Editor.Tests
{
    public sealed class ContentRulesTests
    {
        private const string Script = "aaaa1111";
        private const string MissingAsset = "deadbeef";
        private const string Header = "%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n";
        private const string ShapeHead = "--- !u!114 &100\nMonoBehaviour:\n  m_ObjectHideFlags: 0\n  m_Script: {fileID: 11500000, guid: " + Script + ", type: 3}\n";
        private const string GoodPalette = "  _palette: {fileID: 11400000, guid: bbbb2222, type: 2}\n";
        private const string GoodMaterial = "  _material: {fileID: 2100000, guid: cccc3333, type: 2}\n";
        private const string InstanceHead = "--- !u!1001 &200\nPrefabInstance:\n  m_ObjectHideFlags: 0\n  serializedVersion: 2\n  m_Modification:\n    m_Modifications:\n    - target: {fileID: 1, guid: eeee5555, type: 3}\n";

        private static IEnumerable<TestCaseData> Scenes()
        {
            yield return new TestCaseData(Header + ShapeHead + "  _palette: {fileID: 0}\n" + GoodMaterial, 1)
                .SetName("CheckSceneText_ShapeWithClearedPalette_IsFound");
            yield return new TestCaseData(Header + ShapeHead + GoodPalette, 1)
                .SetName("CheckSceneText_ShapeWithoutMaterial_IsFound");
            yield return new TestCaseData(Header + ShapeHead + GoodPalette + "  _material: {fileID: 2100000, guid: " + MissingAsset + ", type: 2}\n", 1)
                .SetName("CheckSceneText_ShapeWithDeletedMaterial_IsFound");
            yield return new TestCaseData(Header + InstanceHead + "      propertyPath: _material\n      value: \n      objectReference: {fileID: 0}\n", 1)
                .SetName("CheckSceneText_InstanceClearingMaterial_IsFound");
            yield return new TestCaseData(Header + ShapeHead + GoodPalette + GoodMaterial + InstanceHead + "      propertyPath: _palette\n      value: \n      objectReference: {fileID: 11400000, guid: bbbb2222, type: 2}\n", 0)
                .SetName("CheckSceneText_CleanShapeAndInstance_FindsNothing");
        }

        [TestCaseSource(nameof(Scenes))]
        public void CheckSceneTextFindsBrokenShapeReferences(string yaml, int expected)
        {
            List<string> found = ContentRules.CheckSceneText("Main.unity", yaml, Script, guid => guid != MissingAsset);

            Assert.That(found, Has.Count.EqualTo(expected), string.Join("\n", found));
        }
    }
}
