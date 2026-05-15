using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NPCInteraction : MonoBehaviour, IInteractable
{
    [SerializeField] private ChatBubble chatBubble;
    [SerializeField] private string interactText;
    [TextArea(2,6)]
    [SerializeField] private string npcDialogue;

    private bool isInteracting = false;
    private bool playerInRange;
    
    public void Interact() {
        print("Interact from NPM");
        if (!isInteracting) {
            chatBubble.OpenText(npcDialogue);
        } else {
            chatBubble.CloseText();
        }
        isInteracting = !isInteracting;
    }

    public void StopInteraction() {
        if (!isInteracting) return;
        isInteracting = false;
        chatBubble.CloseText();
    }

    public string GetInteractText() {
        return interactText;
    }

}
