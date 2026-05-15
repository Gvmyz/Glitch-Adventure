using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public Texture2D cursorTexture;
    public Vector2 hotSpot = Vector2.zero;
    public float cursorScale = 2f; // Adjust scale factor

    private void Start() {
        Texture2D resizedCursor = ResizeCursor(cursorTexture, cursorScale);
        Cursor.SetCursor(resizedCursor, hotSpot, CursorMode.Auto);
    }

    private Texture2D ResizeCursor(Texture2D original, float scale) {
        int newWidth = Mathf.RoundToInt(original.width * scale);
        int newHeight = Mathf.RoundToInt(original.height * scale);

        // Create a new texture with the correct size
        Texture2D resized = new Texture2D(newWidth, newHeight, TextureFormat.RGBA32, false);

        // Resize using bilinear interpolation (avoids pixel mismatch issues)
        for (int x = 0; x < newWidth; x++) {
            for (int y = 0; y < newHeight; y++) {
                float u = x / (float)newWidth;
                float v = y / (float)newHeight;
                resized.SetPixel(x, y, original.GetPixelBilinear(u, v));
            }
        }

        resized.Apply(); // Apply changes
        return resized;
    }
}
