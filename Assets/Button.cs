using UnityEngine;
using UnityEngine.InputSystem.Android;

public class Button : MonoBehaviour
{
    public TMPro.TMP_InputField Input = null;
    public TMPro.TMP_InputField Password = null;
    public TMPro.TMP_InputField Output = null;


    public void CaesarENCRYPT()
    {
        int NumberOfStepsToMove = int.Parse(Password.text);
        string textToManipulate = Input.text;

        while(AndroidStepCounter >= textToManipulate.Length)
        {

        }

        Output.text = textToManipulate;
    }
    public void ENCRYPT()
    {

    }

    public void DECRYPT()
    {
       
        //Output.text = Input.text.Remove(Input.text.IndexOf(Password.text), Password.text.Length);
    }
}