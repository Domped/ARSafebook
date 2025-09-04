using UnityEngine;
using System.Collections;


using TMPro;
    
    public class TeleType : MonoBehaviour
    {


        //[Range(0, 100)]
        //public int RevealSpeed = 50;

        public string textToShow = "";
        public float timeToShow = 0;
        public float rychlostniKoeficient = 0.6f;

        //private string label02 = "Example <sprite=2> of using <sprite=7> <#ffa000>Graphics Inline</color> <sprite=5> with Text in <font=\"Bangers SDF\" material=\"Bangers SDF - Drop Shadow\">TextMesh<#40a0ff>Pro</color></font><sprite=0> and Unity<sprite=2>";

          
        private TMP_Text m_textMeshPro;


        //public void setup()
        void Awake()
        {
            //m_textMeshPro = GetComponent<TMP_Text>();
            m_textMeshPro = GetComponent<TextMeshProUGUI>();
        }

        public IEnumerator showText()
        {

        //    Debug.Log("********************* start coroutine " + textToShow);


            textToShow = textToShow.Replace("<br>", "<");

            float waitTime = rychlostniKoeficient * (timeToShow / textToShow.Length);

            foreach (char c in textToShow)
            {
                if(c == '<')
                {
                    m_textMeshPro.text = m_textMeshPro.text + "<br>";
                    continue;
                }
                m_textMeshPro.text = m_textMeshPro.text + c.ToString();

                while (coroutinePaused)
                {
                    yield return new WaitForSeconds(0.2f);
                }

               // Debug.Log("**** " + waitTime);

                yield return new WaitForSeconds(waitTime);
            }

        }

        bool coroutinePaused = false;



        public void pause()
        {
            coroutinePaused = true;
        }
        public void resume()
        {
            coroutinePaused = false;
        }




        public void reset()
        {
            StopAllCoroutines();
            textToShow = "";
            m_textMeshPro.text = "";
        }

        /*
        m_textMeshPro.text = "";

        for (int i = 0; i < totalVisibleCharacters; i++)
        {
            visibleCount = counter % (totalVisibleCharacters + 1);

            m_textMeshPro.maxVisibleCharacters = i;// visibleCount; // How many characters should TextMeshPro display?

            // Once the last character has been revealed, wait 1.0 second and start over.
            //  if (visibleCount >= totalVisibleCharacters)
            // {
            //yield return new WaitForSeconds(1.0f);
            //m_textMeshPro.text = label02;
            //yield return new WaitForSeconds(1.0f);
            //m_textMeshPro.text = label01;
            //yield return new WaitForSeconds(1.0f);
            //  }

            //  counter += 1;

            yield return new WaitForSeconds(0.005f);
        }
        */



        /*
        IEnumerator Start()
        {
            //label01 = m_textMeshPro.text;
            // Force and update of the mesh to get valid information.
            m_textMeshPro.ForceMeshUpdate();

            int totalVisibleCharacters = label01.Length;
            //int totalVisibleCharacters = m_textMeshPro.textInfo.characterCount; // Get # of Visible Character in text object
            int counter = 0;
            int visibleCount = 0;


            for (int i = 0; i < totalVisibleCharacters;i++)
           // while (true)
            {
                visibleCount = counter % (totalVisibleCharacters + 1);

            m_textMeshPro.maxVisibleCharacters = i;// visibleCount; // How many characters should TextMeshPro display?

                // Once the last character has been revealed, wait 1.0 second and start over.
              //  if (visibleCount >= totalVisibleCharacters)
               // {
                    //yield return new WaitForSeconds(1.0f);
                    //m_textMeshPro.text = label02;
                    //yield return new WaitForSeconds(1.0f);
                    //m_textMeshPro.text = label01;
                    //yield return new WaitForSeconds(1.0f);
              //  }

              //  counter += 1;

                yield return new WaitForSeconds(0.005f);
              }
        }
        */
        //Debug.Log("Done revealing the text.");
    }


