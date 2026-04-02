using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIandSound : MonoBehaviour
{

    public TMP_Text infoBox;

    public AudioClip Marsclip1;
    public AudioClip Marsclip2;
    public AudioClip Marsclip3;

    AudioSource audio;

    string UIState = "void"; //starting point
    int infoID = 1; //pointer to info text


        string marsText1 = "Mars is the fourth planet from the Sun and is often called the “Red Planet” \n"
                        + "because of its reddish appearance, caused by iron oxide (rust) on its surface.";
    string marsText2 = "It has a thin atmosphere made mostly of carbon dioxide and is much colder than Earth. \n" 
                        +"Mars has the largest volcano in the solar system, Olympus Mons, and deep valleys like Valles Marineris.";
    string marsText3 = "Scientists study Mars closely because it may have once had liquid , \n"
                        +"water and could have supported microbial life in the past.";
                        /*
    string marsText1 = "Earth is the third planet from the Sun and the only known planet to support life. About 71% of its surface is covered by water, with the rest made up of continents and islands.";
    string marsText2 = "It has a protective atmosphere composed mainly of nitrogen and oxygen, \n" 
                        +"which helps regulate temperature and shield life from harmful radiation.";
    string marsText3 = "Earth rotates on its axis once every 24 hours, causing day and night, \n"
                        +"and orbits the Sun once every 365 days, creating the seasons.";
*/


    // Start is called before the first frame update
    void Start()
    {
        audio = GetComponent<AudioSource>();     
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))//left mouse click
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 100))
            {                
                if (hit.transform.tag == "mars")
                {                   
                    UIState = "Mars";
                    infoID = 1;
                    infoBox.text = marsText1;
                    audio.PlayOneShot(Marsclip1, 1);
                }

                if (hit.transform.tag == "earth")
                {
                    infoBox.text = "Earth \n  Mostly Harmless!";
                    UIState = "Earth";
                }


                if (hit.transform.tag == "marsInfo")
                {
                    Destroy(hit.transform.gameObject);
                    infoBox.text = "Select a Planet";
                    UIState = "void";

                }


                if (hit.transform.tag == "earthInfo")
                {
                    Destroy(hit.transform.gameObject);
                    infoBox.text = "Select a Planet";
                    UIState = "void";

                }

            }
        }
    }

    public void nextButton()
    {
        if(audio.isPlaying)
        {
            audio.Stop();
        }
        
        if (UIState == "Mars")
        {
            switch(infoID)
            { 
                case(1):
                    infoID = 2;
                    infoBox.text = marsText2;
                    audio.PlayOneShot(Marsclip2, 1f);
                    break;
                case (2):        
                    infoID = 3;
                    infoBox.text = marsText3;
                    audio.PlayOneShot(Marsclip3, 1f); //To Add
                    break;
                default:
                    break;
            }
        }

        if (UIState == "Earth")
        {

        }
    }
}