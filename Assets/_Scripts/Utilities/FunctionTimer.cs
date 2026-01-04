using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
/// <summary>
/// Allows to create a timer from any class and perform any action after timer is out
/// </summary>
public class FunctionTimer {

    private static List<FunctionTimer> activeTimerList;
    private static GameObject initGameObject;

    private static void InitIfNeeded() {
        if (initGameObject == null) {
            initGameObject = new GameObject("FunctionTimer_InitGameObject");
            activeTimerList = new List<FunctionTimer>();
        }
    }

    public static FunctionTimer Create(Action action, float timer, string timerName = null) {
        InitIfNeeded();
        GameObject go = new GameObject("FunctionTimer", typeof(MonoBehaviourHook));
        FunctionTimer functionTimer = new FunctionTimer(action, timer, timerName, go);
        go.GetComponent<MonoBehaviourHook>().onUpdate = functionTimer.Update;

        activeTimerList.Add(functionTimer);
        return functionTimer;
    }

    private static void RemoveTimer(FunctionTimer functionTimer) {
        InitIfNeeded();
        activeTimerList.Remove(functionTimer);
    }

    public static void StopTimer(string timerName) {
        //foreach (var timer in activeTimerList) {
        //    if (timer.timerName == timerName) {
        //        // Stop this timer
        //        timer.DestroySelf();
        //    }
        //} // This will not work, because it modifying the lsit while it's being read

        for (int i = 0; i < activeTimerList.Count; i++) {
            if (activeTimerList[i].timerName == timerName) {
                //Stop this timer
                activeTimerList[i].DestroySelf();
                i--;
            }
        }
    }


    // Dummy class to have acces to monoBehaiour
    public class MonoBehaviourHook : MonoBehaviour {
        public Action onUpdate;
        private void Update() {
            if (onUpdate != null) onUpdate();
        }
    }

    private string timerName;
    private Action action;
    private float timer;
    private float totalTimer;
    private bool isDestroyed;
    private GameObject go;

    private FunctionTimer(Action action, float timer, string timerName, GameObject go) {
        this.timerName = timerName;
        this.action = action;
        this.timer = timer;
        this.totalTimer = timer;
        this.go = go;
        isDestroyed = false;
    }

    public void Update() {
        if (!isDestroyed) {
            timer -= Time.deltaTime;
            if (timer < 0) {
                // Trigger Action
                action();
                DestroySelf();
            }
        }
    }

    public float GetRemainingTime() => timer;
    public float GetProgressNormalized() => 1f - (timer / totalTimer);

    private void DestroySelf() {
        isDestroyed = true;
        UnityEngine.Object.Destroy(go);
        RemoveTimer(this);
    }
}
