using System.Text;
using EasyTextEffects;
using UnityEngine;
using Text = TMPro.TMP_Text;

public class SpeechDynamicTextBehaviour : MonoBehaviour
{
    private const string WordAppendFormat = "<link={0}>{1}</link>";

    [Header("Components")]
    [SerializeField]
    private Text _textPrompt;

    [SerializeField]
    private Text _textResponse;

    [SerializeField]
    private Text _textChunked;

    [Header("Formatting")]
    [SerializeField]
    private string _strFormatPrompt = "{0}";

    [SerializeField]
    private string _strFormatResponse = "{0}";

    [Header("Effect")]
    [SerializeField]
    private bool _useEffect;

    [SerializeField]
    private TextEffect _textEffect;

    [SerializeField]
    private string _effectTag = "word_added";

    private StringBuilder _sb = new StringBuilder(5000);

    public void ClearText()
    {
        _textEffect.Refresh();
        _textEffect.StopManualTagEffects();

        _sb.Clear();
        _textPrompt.text = string.Empty;
        _textResponse.text = string.Empty;

        _textChunked.text = string.Empty;

        // Dima: also clear mesh info since TextEffect does magic and mesh is visible regardless text property
        _textChunked.textInfo.ClearAllMeshInfo();
    }

    public void SetPromptText(string value)
    {
        _textPrompt.text = string.Format(_strFormatPrompt, value);

        RecalculateTextRect(_textPrompt);
    }

    public void SetResponseText(string value)
    {
        _textResponse.text = string.Format(_strFormatResponse, value);

        RecalculateTextRect(_textResponse);
    }

    public void AppendWord(string value)
    {
        var appendValue = _useEffect ? string.Format(WordAppendFormat, _effectTag, value) : value;

        var current = _sb.ToString();

        _sb.Append(value);

        _textChunked.text = current + appendValue;

        RecalculateTextRect(_textChunked);

        if (_useEffect)
        {
            StartEffect();
        }
    }

    private void StartEffect()
    {
        _textEffect.StopManualTagEffects();
        _textEffect.Refresh();
        _textEffect.StartManualTagEffect(_effectTag);
    }

    private static void RecalculateTextRect(Text text)
    {
        var preferredSize = text.GetPreferredValues();

        var textTrasform = text.rectTransform;
        var sizeDelta = textTrasform.sizeDelta;
        sizeDelta.y = preferredSize.y;
        textTrasform.sizeDelta = sizeDelta;
    }
}
