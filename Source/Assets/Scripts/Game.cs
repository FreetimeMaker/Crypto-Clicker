using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Game : MonoBehaviour
{
    public TMP_Text scoreText;
    public float currentScore;
    public float hitPower;
    public float scoreIncreasedPerSecond;
    public float x;
    public float CurrentButton;

    public GameObject BNB;
    public GameObject BTC;
    public GameObject ETH;
    public GameObject LTC;
    public GameObject PEPE;
    public GameObject SHIB;
    public GameObject SOL;
    public GameObject TRX;
    public GameObject usdc;
    public GameObject usdt;

    public int shop1price;
    public TMP_Text shop1text;
    public TMP_Text shop1bt;

    public int shop2price;
    public TMP_Text shop2text;
    public TMP_Text shop2bt;

    public int shop3price;
    public TMP_Text shop3text;
    public TMP_Text shop3bt;

    public int shop4price;
    public TMP_Text shop4text;
    public TMP_Text shop4bt;

    public int shop5price;
    public TMP_Text shop5text;
    public TMP_Text shop5bt;

    public int shop6price;
    public TMP_Text shop6text;
    public TMP_Text shop6bt;

    void Start()
    {
        currentScore = 0;
        hitPower = 1;
        scoreIncreasedPerSecond = 0;
        x = 0f;
        CurrentButton = 0;

        currentScore = PlayerPrefs.GetInt("currentScore", 0);
        CurrentButton = PlayerPrefs.GetInt("CurrentButton", 0);
        hitPower = PlayerPrefs.GetInt("hitPower", 1);
        if (hitPower < 1)
        {
            hitPower = 1;
            PlayerPrefs.SetInt("hitPower", 1); // korrigierten Wert zurückspeichern
        }
        scoreIncreasedPerSecond = PlayerPrefs.GetInt("scoreIncreasedPerSecond", 0);
        x = PlayerPrefs.GetInt("x", 0);
        shop1price = PlayerPrefs.GetInt("shop1price", 25);
        shop2price = PlayerPrefs.GetInt("shop2price", 100);
        shop3price = PlayerPrefs.GetInt("shop3price", 400);
        shop4price = PlayerPrefs.GetInt("shop4price", 400);
        shop5price = PlayerPrefs.GetInt("shop5price", 800);
        shop6price = PlayerPrefs.GetInt("shop6price", 1600);
    }

    void Update()
    {
        scoreText.text = "Cryptos: " + (int)currentScore;

        // Punkte pro Sekunde berechnen
        scoreIncreasedPerSecond = x * Time.deltaTime;
        currentScore += scoreIncreasedPerSecond;

        // Shoptexte updaten
        shop1text.text = "Autoclicker 1: " + shop1price + " Cryptos";
        shop2text.text = "Autoclicker 2: " + shop2price + " Cryptos";
        shop3text.text = "Next Button: " + shop3price + " Cryptos";
        shop4text.text = "Autoclicker 3: " + shop4price + " Cryptos";
        shop5text.text = "Upgrade Cryptos per Click: " + shop5price + " Cryptos";
        shop6text.text = "Upgrade Cryptos per Second: " + shop6price + " Cryptos";

        if (shop1price == 100)
        {
            shop1text.text = "Autoclicker 1: Maxed out";
            shop1bt.text = "Maxed out";
        }

        if (shop2price == 400)
        {
            shop2text.text = "Autoclicker 2: Maxed out";
            shop2bt.text = "Maxed out";
        }
            
        if (shop3price == 409600)
        {
            shop3text.text = "Next Button: Maxed out";
            shop3bt.text = "Maxed out";
        }

        if (shop4price == 1600)
        {
            shop4text.text = "Autoclicker 3: Maxed out";
            shop4bt.text = "Maxed out";
        }

        if (shop5price == 64800)
        {
            shop5text.text = "Upgrade Cryptos per Click: Maxed out";
            shop5bt.text = "Maxed out";
        }

        if (shop6price == 129600)
        {
            shop6text.text = "Upgrade Cryptos per Second: Maxed out";
            shop6bt.text = "Maxed out";
        }

        PlayerPrefs.SetInt("currentScore", (int)currentScore);
        PlayerPrefs.SetInt("CurrentButton", (int)CurrentButton);
        PlayerPrefs.SetInt("hitPower", (int)hitPower);
        PlayerPrefs.SetInt("scoreIncreasedPerSecond", (int)scoreIncreasedPerSecond);
        PlayerPrefs.SetInt("x", (int)x);
        PlayerPrefs.SetInt("shop1price", (int)shop1price);
        PlayerPrefs.SetInt("shop2price", (int)shop2price);
        PlayerPrefs.SetInt("shop3price", (int)shop3price);
        PlayerPrefs.SetInt("shop4price", (int)shop4price);
        PlayerPrefs.SetInt("shop5price", (int)shop5price);
        PlayerPrefs.SetInt("shop6price", (int)shop6price);
    }

    public void Hit()
    {
        currentScore += hitPower;
    }

    public void Shop1()
    {
        if (shop1price <= 75)
        {
            if (currentScore >= shop1price)
            {
                currentScore -= shop1price;
                x += 1;
                shop1price += 25;
            }
        }
    }

    public void Shop2()
    {
        if (shop2price <= 300)
        {
            if (currentScore >= shop2price)
            {
                currentScore -= shop2price;
                x += 2;
                shop2price += 100;
            }
        }
    }

    public void Shop3()
    {
        if (shop3price <= 204800)
        {
            if (currentScore >= shop3price)
            {
                currentScore -= shop3price;
                shop3price *= 2;
                CurrentButton += 1;
                hitPower *= 2;
                x *= 2;
            }
        }
    }

    public void Shop4()
    {
        if (shop4price <= 1200)
        {
            if (currentScore >= shop4price)
            {
                currentScore -= shop4price;
                x += 4;
                shop4price += 400;
            }
        }
    }

    public void Shop5()
    {
        if (shop5price <= 21600)
        {
            if (currentScore >= shop5price)
            {
                currentScore -= shop5price;
                hitPower *= 2;
                shop5price *= 3;
            }
        }
    }

    public void Shop6()
    {
        if (shop6price <= 43200)
        {
            if (currentScore >= shop6price)
            {
                currentScore -= shop6price;
                x *= 2;
                shop6price *= 3;
            }
        }
    }

    public void CB()
    {
        if (CurrentButton == 1)
        {
            BNB.SetActive(false);
            BTC.SetActive(true);
            ETH.SetActive(false);
            LTC.SetActive(false);
            PEPE.SetActive(false);
            SHIB.SetActive(false);
            SOL.SetActive(false);
            TRX.SetActive(false);
            usdc.SetActive(false);
            usdt.SetActive(false);
        }

        if (CurrentButton == 2)
        {
            BNB.SetActive(false);
            BTC.SetActive(false);
            ETH.SetActive(true);
            LTC.SetActive(false);
            PEPE.SetActive(false);
            SHIB.SetActive(false);
            SOL.SetActive(false);
            TRX.SetActive(false);
            usdc.SetActive(false);
            usdt.SetActive(false);
        }

        if (CurrentButton == 3)
        {
            BNB.SetActive(false);
            BTC.SetActive(false);
            ETH.SetActive(false);
            LTC.SetActive(true);
            PEPE.SetActive(false);
            SHIB.SetActive(false);
            SOL.SetActive(false);
            TRX.SetActive(false);
            usdc.SetActive(false);
            usdt.SetActive(false);
        }

        if (CurrentButton == 4)
        {
            BNB.SetActive(false);
            BTC.SetActive(false);
            ETH.SetActive(false);
            LTC.SetActive(false);
            PEPE.SetActive(true);
            SHIB.SetActive(false);
            SOL.SetActive(false);
            TRX.SetActive(false);
            usdc.SetActive(false);
            usdt.SetActive(false);
        }
        
        if (CurrentButton == 5)
        {
            BNB.SetActive(false);
            BTC.SetActive(false);
            ETH.SetActive(false);
            LTC.SetActive(false);
            PEPE.SetActive(false);
            SHIB.SetActive(true);
            SOL.SetActive(false);
            TRX.SetActive(false);
            usdc.SetActive(false);
            usdt.SetActive(false);
        }
        
        if (CurrentButton == 6)
        {
            BNB.SetActive(false);
            BTC.SetActive(false);
            ETH.SetActive(false);
            LTC.SetActive(false);
            PEPE.SetActive(false);
            SHIB.SetActive(false);
            SOL.SetActive(true);
            TRX.SetActive(false);
            usdc.SetActive(false);
            usdt.SetActive(false);
        }
        
        if (CurrentButton == 7)
        {
            BNB.SetActive(false);
            BTC.SetActive(false);
            ETH.SetActive(false);
            LTC.SetActive(false);
            PEPE.SetActive(false);
            SHIB.SetActive(false);
            SOL.SetActive(false);
            TRX.SetActive(true);
            usdc.SetActive(false);
            usdt.SetActive(false);
        }
        
        if (CurrentButton == 8)
        {
            BNB.SetActive(false);
            BTC.SetActive(false);
            ETH.SetActive(false);
            LTC.SetActive(false);
            PEPE.SetActive(false);
            SHIB.SetActive(false);
            SOL.SetActive(false);
            TRX.SetActive(false);
            usdc.SetActive(true);
            usdt.SetActive(false);
        }

        if (CurrentButton == 9)
        {
            BNB.SetActive(false);
            BTC.SetActive(false);
            ETH.SetActive(false);
            LTC.SetActive(false);
            PEPE.SetActive(false);
            SHIB.SetActive(false);
            SOL.SetActive(false);
            TRX.SetActive(false);
            usdc.SetActive(false);
            usdt.SetActive(true);
        }
    }
}
