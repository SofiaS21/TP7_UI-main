using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TMP_InputField input_NumeroIngresado;
    public TextMeshProUGUI txt_ResultadoResta;
    public TextMeshProUGUI txt_GraciasCalcular;

    float numero;
    float resultado;
    float contador;


    // Start is called before the first frame update
    void Start()
    {
        txt_ResultadoResta.gameObject.SetActive(false);
        txt_GraciasCalcular.gameObject.SetActive(false);

        contador = 0;

    }

    public void MostrarResultado()
    {
        if (contador == 0)
        {
        resultado = int.Parse(input_NumeroIngresado.text);
        numero = int.Parse(input_NumeroIngresado.text);

        }

        numero = numero - 1;
        txt_ResultadoResta.gameObject.SetActive(true);
        txt_GraciasCalcular.gameObject.SetActive(true);
  

        txt_ResultadoResta.text = "El resultado de la resta entre " + resultado + " y " + 1 + " es: " + (numero).ToString();
        contador = contador + 1;

    }
}
