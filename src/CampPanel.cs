using System;
using System.Collections.Generic;
using HarmonyLib;
using SuperFantasyKingdom;
using SuperFantasyKingdom.Buildings;
using SuperFantasyKingdom.Clickable;
using SuperFantasyKingdom.UI;
using UnityEngine;
using UnityEngine.UI;

namespace ResourceCampUpgrades
{
    [HarmonyPatch(typeof(UIOverlayVariable), nameof(UIOverlayVariable.Generate),
        typeof(Building), typeof(List<UIBuildingOverlayElement>), typeof(string))]
    internal static class AppendCampPanel
    {
        private static void Prefix(Building building, ref List<UIBuildingOverlayElement> elements)
        {
            if (!(building is BuildingResourceWorld site) || !Camps.CanUse(site))
                return;

            elements = elements == null ? new List<UIBuildingOverlayElement>() :
                new List<UIBuildingOverlayElement>(elements);
            // The camp's original one-unit description is now part of the upgrade panel.
            if (elements.Count > 0 && elements[0]?.GetType() == typeof(UIBuildingOverlayElementLocalized))
                elements.RemoveAt(0);

            elements.Insert(0, new CampPanel());
        }
    }

    internal sealed class CampPanel : UIBuildingOverlayElement
    {
        public override GameObject Draw(Building building)
        {
            var site = (BuildingResourceWorld)building;
            var panel = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("UI/OverlayMessage"),
                GetOverlaySelection()).GetComponent<UIOverlayMessage>();
            // The native selection overlay supplies the frame, padding and preferred-size layout.
            panel.GetComponent<Image>().enabled = false;
            panel.GetComponent<ContentSizeFitter>().enabled = false;
            panel.GetComponent<VerticalLayoutGroup>().padding = new RectOffset();
            Render(panel, site);
            return null;
        }

        private static void Render(UIOverlayMessage panel, BuildingResourceWorld site)
        {
            var state = Camps.State(site);
            int level = state.Level;
            var resource = RaceManager.Instance.GetResourceData(site.GetResource());
            string icon = $"<sprite name={resource.icon.name}>";
            string payout = $"Morning shipment  {UpgradeState.Payout(level)} {icon}";
            string status = $"Camp level {state.CampLevel}/{UpgradeState.MaxCampLevel}";
            var cancel = panel.transform.Find("Buttons/Cancel").GetComponent<Button>();

            panel.SetCancel("", () => OverlayManager.Instance.Cancel());
            if (level == UpgradeState.Maximum)
            {
                panel.SetMessage($"<color=#FFF0D4>{status} (Max level)\n{payout}</color>");
                panel.RemoveAccept();
                GamepadManager.Instance.SetGameObjectToSelect(cancel.gameObject, force: true);
                return;
            }

            var price = new ResourceAmount(ResourceType.Coins, UpgradeState.Price(level));
            bool affordable = ResourceManager.Instance.GetCoins() >= price.amount;
            string nextPayout = $"{UpgradeState.Payout(level + 1)} {icon}";
            string reason = affordable ? "" : "\nNot enough coins";
            panel.SetMessage($"<color=#FFF0D4>{status}\n{payout}\nAfter upgrade  {nextPayout}{reason}</color>");
            var buy = panel.SetAccept(price, () =>
            {
                if (panel == null || !panel.gameObject.activeInHierarchy)
                    return;

                if (Camps.TryPurchase(site, level))
                    OverlayManager.Instance.Confirm();
                else if (Camps.CanUse(site))
                    Render(panel, site);
            });
            buy.interactable = affordable;
            GamepadManager.Instance.SetGameObjectToSelect((affordable ? buy : cancel).gameObject, force: true);
        }
    }

    [HarmonyPatch(typeof(BuildingResourceWorld), "Start", new Type[] { })]
    internal static class AddMissingCampClick
    {
        private static void Postfix(BuildingResourceWorld __instance)
        {
            if (Camps.IsCamp(__instance) && __instance.GetComponent<UIBuildingOverlay>() == null &&
                __instance.GetComponent<CampClick>() == null)
                __instance.gameObject.AddComponent<CampClick>();
        }
    }

    // The Undead bone camp has the native Click collider but no overlay component.
    public sealed class CampClick : ClickableSprite
    {
        private BuildingResourceWorld site;

        protected override void Awake()
        {
            site = GetComponent<BuildingResourceWorld>();
            boxCollider2D = transform.Find("Click")?.GetComponent<BoxCollider2D>();
            doNotHighlight = true;
            base.Awake();
        }

        public override bool IsInteractable() => Camps.CanUse(site) && boxCollider2D != null &&
            base.IsInteractable();

        public override void OnClick()
        {
            if (IsInteractable() && !SpellManager.Instance.IsAtCasting() &&
                !FaithManager.Instance.IsInWorshipperMode() && !FaithManager.Instance.IsInExtraSpecialistMode())
                OverlayManager.Instance.OverlayVariable(site, new List<UIBuildingOverlayElement>(), site.GetTitle());
        }
    }
}
