using System;
using UnityEngine;
using UnityEngine.UI;
using Voodoo.Tiny.Sauce.Privacy;

// Mevcut AdMob gizlilik düğmesinden bağımsız olarak TinySauce tercihlerini açar.
[RequireComponent(typeof(Button))]
public sealed class TinySaucePrivacyButton : MonoBehaviour
{
    private Button button;
    private bool opening;
    private void Awake() { button = GetComponent<Button>(); }
    private void OnEnable()
    {
        if (button == null) button = GetComponent<Button>();
        button.onClick.AddListener(Open);
    }
    private void OnDisable() { button.onClick.RemoveListener(Open); }
    private async void Open()
    {
        if (opening) return;
        var manager = FindFirstObjectByType<PrivacyManager>();
        if (manager == null)
        {
            Debug.LogWarning("TinySauce privacy requires starting from TinySaucePreload.");
            return;
        }
        opening = true;
        try { await manager.OpenPrivacyScreen(); }
        catch (Exception exception) { Debug.LogWarning("TinySauce privacy: " + exception.Message); }
        finally { opening = false; }
    }
}
