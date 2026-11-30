using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 結果画面の SHARE ボタン（Button と同じオブジェクトに付ける。Button の On Click は空のままでよい）。
/// 押すと、このプレイの結果を入れた X（Twitter）の投稿画面を新しいタブで開く。
/// WebGL では押し下げた時点でブラウザに「指を離したら開く」を登録する（ポップアップブロックを避けるため。Share.jslib）。
/// エディタではクリックで Application.OpenURL を呼ぶ。
/// </summary>
public class ShareButton : MonoBehaviour, IPointerDownHandler, IPointerClickHandler
{
    [SerializeField] GameManager gameManager;

    [Tooltip("投稿の本文。{score} {accidents} {combo} {time} をこのプレイの値に置き換える")]
    [TextArea]
    [SerializeField] string message = "I scored {score} points in PORTAL PANIC! ({accidents} accidents / max combo {combo})";
    [Tooltip("投稿に付けるゲームページの URL（空なら付けない）")]
    [SerializeField] string pageUrl = "https://shacchin.itch.io/shacchin-gameoff-proto";
    [Tooltip("ハッシュタグ。カンマ区切りで複数、# は付けない（空なら付けない）")]
    [SerializeField] string hashtags = "GameOff";

    const string IntentUrl = "https://twitter.com/intent/tweet";

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    static extern void OpenUrlOnPointerUp(string url);

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        OpenUrlOnPointerUp(BuildShareUrl());
    }

    public void OnPointerClick(PointerEventData eventData) { }
#else
    public void OnPointerDown(PointerEventData eventData) { }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        Application.OpenURL(BuildShareUrl());
    }
#endif

    string BuildShareUrl()
    {
        string url = $"{IntentUrl}?text={Uri.EscapeDataString(BuildMessage())}";
        if (!string.IsNullOrEmpty(pageUrl)) url += $"&url={Uri.EscapeDataString(pageUrl)}";
        if (!string.IsNullOrEmpty(hashtags)) url += $"&hashtags={Uri.EscapeDataString(hashtags)}";
        return url;
    }

    string BuildMessage()
    {
        if (gameManager == null) return message;

        int seconds = Mathf.FloorToInt(gameManager.PlayTime);
        return message
            .Replace("{score}", gameManager.Score.ToString())
            .Replace("{accidents}", gameManager.AccidentCount.ToString())
            .Replace("{combo}", gameManager.MaxCombo.ToString())
            .Replace("{time}", $"{seconds / 60:00}:{seconds % 60:00}");
    }
}
