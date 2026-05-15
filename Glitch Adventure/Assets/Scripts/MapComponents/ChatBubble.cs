using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ChatBubble : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    private Animator animator;

    private void Awake() {
        animator = GetComponent<Animator>();
    }

    public void OpenText(string textContent) {
        text.text = "";
        print("In Open Text with: " + textContent);
        gameObject.SetActive(true);
        animator.SetBool("isShowing", true);
        StartCoroutine(TypeText(textContent));
    }

    public void CloseText() {
        print("In Close Text");
        animator.SetBool("isShowing", false);
    }

    private void Deactivate() {
        text.text = "";
        gameObject.SetActive(false);
    }

    private IEnumerator TypeText(string fullText) {
        text.text = "";
        foreach (char letter in fullText) {
            text.text += letter;
            yield return new WaitForSeconds(0.05f);
        }
    }
}
