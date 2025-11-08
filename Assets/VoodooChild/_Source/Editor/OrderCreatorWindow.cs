using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using VoodooChild._Source.Orders;
using VoodooChild._Source.Craft;

namespace VoodooChild._Source.Editor
{
    public class OrderCreatorWindow : EditorWindow
    {
        private string savePath = "Assets/VoodooChild/OrdersData";
        private string orderName = "NewOrder";
        private string orderDescription = "";
        private OrderSO.OrderType orderType = OrderSO.OrderType.Peaceful;

        private List<OrderResultData> orderResults = new List<OrderResultData>();
        private Vector2 scrollPos;

        [MenuItem("VoodooChild/Order Creator")]
        public static void ShowWindow()
        {
            GetWindow<OrderCreatorWindow>("Order Creator");
        }

        [Serializable]
        private class OrderResultData
        {
            public string name = "NewResult"; // новое поле Name
            public string description;
            public float karmaModifier;
            public float reputationModifier;
            public List<OrderResultSO.CategoryTarget> categoryTargets = new();
            public bool foldout = true;
        }

        private void OnGUI()
        {
            GUILayout.Label("Order Creator", EditorStyles.boldLabel);

            savePath = EditorGUILayout.TextField("Save Path", savePath);
            orderName = EditorGUILayout.TextField("Order Name", orderName);
            orderDescription = EditorGUILayout.TextField("Order Description", orderDescription);
            orderType = (OrderSO.OrderType)EditorGUILayout.EnumPopup("Order Type", orderType);

            EditorGUILayout.Space(10);
            GUILayout.Label("Order Results", EditorStyles.boldLabel);

            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

            for (int i = 0; i < orderResults.Count; i++)
            {
                var result = orderResults[i];
                result.foldout = EditorGUILayout.Foldout(result.foldout, $"Result {i + 1}", true);
                if (result.foldout)
                {
                    EditorGUI.indentLevel++;
                    result.name = EditorGUILayout.TextField("Name", result.name);
                    result.description = EditorGUILayout.TextField("Description", result.description);
                    result.karmaModifier = EditorGUILayout.FloatField("Karma Modifier", result.karmaModifier);
                    result.reputationModifier = EditorGUILayout.FloatField("Reputation Modifier", result.reputationModifier);

                    EditorGUILayout.Space(4);
                    GUILayout.Label("Category Targets:", EditorStyles.miniBoldLabel);

                    int removeIdx = -1;
                    for (int j = 0; j < result.categoryTargets.Count; j++)
                    {
                        EditorGUILayout.BeginHorizontal();

                        var target = result.categoryTargets[j];

                        target.category = (BuffCategory)EditorGUILayout.EnumPopup(target.category);
                        target.value = EditorGUILayout.Slider(target.value, -1, 1);

                        if (GUILayout.Button("X", GUILayout.Width(20)))
                            removeIdx = j;

                        result.categoryTargets[j] = target;

                        EditorGUILayout.EndHorizontal();
                    }

                    if (removeIdx >= 0)
                        result.categoryTargets.RemoveAt(removeIdx);

                    if (GUILayout.Button("+ Add Category Target"))
                        result.categoryTargets.Add(new OrderResultSO.CategoryTarget());

                    EditorGUI.indentLevel--;
                    EditorGUILayout.Space(5);
                }

                if (GUILayout.Button("Remove This Result"))
                {
                    orderResults.RemoveAt(i);
                    i--;
                }

                EditorGUILayout.Space(8);
            }

            if (GUILayout.Button("+ Add New Result"))
            {
                var newResult = new OrderResultData();

                // Создаем сразу 5 категорий с правильными enum
                newResult.categoryTargets = new List<OrderResultSO.CategoryTarget>
                {
                    new OrderResultSO.CategoryTarget { category = BuffCategory.Emotion, value = 0 },
                    new OrderResultSO.CategoryTarget { category = BuffCategory.Fate, value = 0 },
                    new OrderResultSO.CategoryTarget { category = BuffCategory.Influence, value = 0 },
                    new OrderResultSO.CategoryTarget { category = BuffCategory.Body, value = 0 },
                    new OrderResultSO.CategoryTarget { category = BuffCategory.Spirit, value = 0 }
                };

                orderResults.Add(newResult);
            }

            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space(15);
            if (GUILayout.Button("Create Order and Results", GUILayout.Height(30)))
            {
                CreateOrderAndResults();
            }
        }

        private void CreateOrderAndResults()
        {
            if (string.IsNullOrEmpty(orderName))
            {
                Debug.LogError("Order name cannot be empty!");
                return;
            }

            string fullPath = $"{savePath}/{orderName}";
            if (!AssetDatabase.IsValidFolder(fullPath))
            {
                AssetDatabase.CreateFolder(savePath, orderName);
            }

            List<OrderResultSO> createdResults = new();

            // Создаем результаты
            foreach (var data in orderResults)
            {
                var result = ScriptableObject.CreateInstance<OrderResultSO>();

                typeof(OrderResultSO).GetField("<Description>k__BackingField",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    ?.SetValue(result, data.description);

                typeof(OrderResultSO).GetField("<KarmaModifier>k__BackingField",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    ?.SetValue(result, data.karmaModifier);

                typeof(OrderResultSO).GetField("<ReputationModifier>k__BackingField",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    ?.SetValue(result, data.reputationModifier);

                typeof(OrderResultSO).GetField("<CategoryTargets>k__BackingField",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    ?.SetValue(result, new List<OrderResultSO.CategoryTarget>(data.categoryTargets));

                string resultPath = $"{fullPath}/{data.name.Replace(" ", "_")}_Result.asset";
                AssetDatabase.CreateAsset(result, resultPath);
                createdResults.Add(result);
            }

            // Создаем основной заказ
            var order = ScriptableObject.CreateInstance<OrderSO>();

            typeof(OrderSO).GetField("<Description>k__BackingField",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(order, orderDescription);

            typeof(OrderSO).GetField("<Type>k__BackingField",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(order, orderType);

            typeof(OrderSO).GetField("<OrderResults>k__BackingField",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(order, createdResults);

            string orderPath = $"{fullPath}/{orderName}_Order.asset";
            AssetDatabase.CreateAsset(order, orderPath);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"✅ Created Order '{orderName}' with {createdResults.Count} results at '{fullPath}'");
        }
    }
}
