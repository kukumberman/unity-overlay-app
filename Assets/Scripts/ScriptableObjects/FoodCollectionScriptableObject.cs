using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "",
    menuName = "SO/Collection/" + nameof(FoodCollectionScriptableObject)
)]
public class FoodCollectionScriptableObject : ScriptableObject
{
    public List<FoodItemScriptableObject> Items;
}
