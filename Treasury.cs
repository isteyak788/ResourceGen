using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Treasury : MonoBehaviour
{
    [System.Serializable]
    public class Account
    {
        public string name;
        public float initialBalance;
        public float dailyIncrease;
        public TMP_Text textMeshPro; // Use TMP_Text for both TMP and TMPUGUI

        [HideInInspector]
        public float currentBalance;
    }

    public List<Account> accounts;

    void OnEnable()
    {
        // Subscribe to the OnNewDay event from the TimeManager.
        // This is done in OnEnable to handle the case where the object is re-enabled.
        // A check is made to ensure TimeManager.Instance is not null before subscribing.
        // The subscription logic is handled in both OnEnable and Start to cover
        // both initial scene load and subsequent re-enabling.
        // It's a defensive programming practice.
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.OnNewDay += OnNewDayPassed;
        }
    }
    
    void Start()
    {
        InitializeAccounts();
        UpdateAllBalances();
        
        // This is the most reliable place for the initial subscription,
        // as Start() is guaranteed to run after all Awake() calls.
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.OnNewDay += OnNewDayPassed;
        }
    }

    void OnDisable()
    {
        // Unsubscribe from the event to prevent memory leaks when the object is destroyed or disabled.
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.OnNewDay -= OnNewDayPassed;
        }
    }

    void InitializeAccounts()
    {
        foreach (Account account in accounts)
        {
            account.currentBalance = account.initialBalance;
        }
    }

    // This method is now triggered by the OnNewDay event.
    private void OnNewDayPassed(int day, int month, int year)
    {
        foreach (Account account in accounts)
        {
            account.currentBalance += account.dailyIncrease;
        }
        UpdateAllBalances();
    }

    void UpdateAllBalances()
    {
        foreach (Account account in accounts)
        {
            UpdateAccountText(account);
        }
    }

    void UpdateAccountText(Account account)
    {
        if (account.textMeshPro != null)
        {
            account.textMeshPro.text = account.name + ": $" + account.currentBalance.ToString("F2");
        }
    }
}
