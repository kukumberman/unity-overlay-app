using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using UnityEngine;

public class FoodManager : MonoBehaviour
{
    [SerializeField]
    private OverlayBehaviour _overlayBehaviour;

    [SerializeField]
    private ChatManager _chatManager;

    [SerializeField]
    private FoodCollectionScriptableObject _foodCollection;

    [SerializeField]
    private string _strFormatPrompt = "Eat this {0}";

    private void OnEnable()
    {
        _overlayBehaviour.OnFilesDropped += OverlayBehaviour_OnFilesDropped;

        TrayItems.OnItemClicked += TrayItems_OnItemClicked;
    }

    private void OnDisable()
    {
        _overlayBehaviour.OnFilesDropped -= OverlayBehaviour_OnFilesDropped;

        TrayItems.OnItemClicked -= TrayItems_OnItemClicked;
    }

    private void OverlayBehaviour_OnFilesDropped(List<string> files)
    {
        if (files.Count == 1)
        {
            ProcessFood(files[0]);
        }
    }

    private void TrayItems_OnItemClicked(ToolStripMenuItem menuItem)
    {
        if (menuItem == TrayItems.ButtonSpawnFood)
        {
            SpawnFood();
        }
    }

    private void SpawnFood()
    {
        var directory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

        for (int i = 0; i < _foodCollection.Items.Count; i++)
        {
            var item = _foodCollection.Items[i];

            var path = Path.Combine(directory, EncodeName(item));
            var bytes = item.Texture.EncodeToPNG();

            File.WriteAllBytes(path, bytes);
        }
    }

    private async void ProcessFood(string path)
    {
        var food = DecodeFoodFromFile(path);

        if (food == null)
        {
            return;
        }

        Debug.Log(food.Id);

        if (
            _chatManager != null
            && _chatManager.enabled
            && _chatManager.gameObject.activeInHierarchy
        )
        {
            var prompt = string.Format(_strFormatPrompt, food.DisplayName);
            await _chatManager.DoChatWithText(prompt);
        }

        File.Delete(path);
    }

    private FoodItemScriptableObject DecodeFoodFromFile(string path)
    {
        var fileName = Path.GetFileName(path);

        if (!fileName.EndsWith(".png"))
        {
            return null;
        }

        var split = fileName.Split('_');

        if (split.Length != 2)
        {
            return null;
        }

        var id = split[0];

        var food = _foodCollection.Items.Find(x => x.Id == id);

        return food;
    }

    private static string EncodeName(FoodItemScriptableObject food)
    {
        var guid = Guid.NewGuid().ToString().Substring(0, 6);
        var fileName = string.Format("{0}_{1}.png", food.Id, guid);
        return fileName;
    }
}
