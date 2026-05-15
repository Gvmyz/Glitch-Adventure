using System;
using UnityEngine;

public class FlagPanelInteraction : MonoBehaviour, IInteractable {
    [SerializeField] private ChatBubble flagTextBubble;
    [SerializeField] private string interactionText;
    [TextArea(1,2)]
    [SerializeField] private string flagText;

    [SerializeField] private int flagNumber;

    private bool isInteracting = false;
    private bool playerInRange;

    public void Interact() {
        print($"Interact with flag {flagNumber}");
        if (!isInteracting) {
            UDPClientSender.Instance.ReceivedFlagText += InstanceOnReceivedFlagText;
            _ = UDPClientSender.Instance.SendFLGPacket(flagNumber);
        }
        else {
            flagTextBubble.CloseText();
        }
        isInteracting = !isInteracting;
    }

    private void InstanceOnReceivedFlagText(string receivedFlagText) {
        print("Received text");
        flagText = receivedFlagText;
        flagTextBubble.OpenText(flagText);
        UDPClientSender.Instance.ReceivedFlagText -= InstanceOnReceivedFlagText;
    }

    public void StopInteraction() {
        if (!isInteracting) return;
        isInteracting = false;
        flagTextBubble.CloseText();
    }

    public string GetInteractText() {
        return interactionText;
    }
}