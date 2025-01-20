using JetBrains.Annotations;
using TMPro;
using UnityEngine;

public class ChatView : MonoBehaviour
{
    [SerializeField]
    private ChatManager _chatManager;

    [SerializeField]
    private GameObject _container;

    [SerializeField]
    private TMP_InputField _inputField;

    [UsedImplicitly]
    public async void OnClickSubmit()
    {
        var prompt = _inputField.text.Trim();

        _container.SetActive(false);

        await _chatManager.DoChatWithText(prompt);

        _container.SetActive(true);
    }
}
