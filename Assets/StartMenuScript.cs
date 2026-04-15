using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartMenuScript : MonoBehaviour
{
    public Texture2D fadeOutTexture; // The texture that will overlay the screen during fading.
    public float fadeSpeed = 0.8f; // The fading speed.

    private int drawDepth = -1000;
    private float alpha = 1.0f;
    private int fadeDir = -1;
    public void StartGame()
    {
        StartCoroutine(ChangeLevel(1));
    }
    public void ExitGame()
    {
        Application.Quit();
    }
    IEnumerator ChangeLevel(int sceneNumber)
    {
        float fadeTime = BeginFade(1); // Start fading out.
        yield return new WaitForSeconds(fadeTime); // Wait for the fading effect to complete.
        Application.LoadLevel(sceneNumber); // Load the next scene (change 'sceneNumber' to the appropriate scene number).
    }
    public float BeginFade(int direction)
    {
        fadeDir = direction;
        return 1.0f / fadeSpeed;
    }
    void OnGUI()
    {
        alpha += fadeDir * fadeSpeed * Time.deltaTime;
        GUI.color = new Color(GUI.color.r, GUI.color.g, GUI.color.b, alpha);
        GUI.depth = drawDepth;
        Rect dimension = new Rect(0, 0, Screen.width, Screen.height);
        GUI.DrawTexture(dimension, fadeOutTexture);
    }
}
