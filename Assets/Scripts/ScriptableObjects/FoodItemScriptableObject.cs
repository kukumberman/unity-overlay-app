using UnityEngine;

[CreateAssetMenu(fileName = "", menuName = "SO/Item/" + nameof(FoodItemScriptableObject))]
public class FoodItemScriptableObject : ScriptableObject
{
    public string Id;
    public string DisplayName;
    public Texture2D Texture;
}
