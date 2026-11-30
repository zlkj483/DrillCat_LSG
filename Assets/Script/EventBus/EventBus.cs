using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class EventBus
{
    // 이벤트 타입별 구독자 리스트
    private static readonly Dictionary<Type, IList> _subscribers = new();

    private static List<Action<T>> GetList<T>()
    {
        var type = typeof(T);

        if (!_subscribers.TryGetValue(type, out var list))
        {
            list = new List<Action<T>>();
            _subscribers[type] = list;
        }

        return (List<Action<T>>)list;
    }

    // 구독 (강한 참조: 반드시 OnDisable/OnDestroy에서 Unsubscribe)
    public static void Subscribe<T>(Action<T> callback)
    {
        var list = GetList<T>();
        if (!list.Contains(callback)) list.Add(callback); // 중복 구독 방지
    }

    // 해지
    public static void Unsubscribe<T>(Action<T> callback)
    {
        GetList<T>().Remove(callback);
    }

    // 발행
    public static void Publish<T>(T eventData)
    {
        var list = GetList<T>();
        if (list.Count == 0) return;

        var snapshot = list.ToArray(); // 구독/해지가 중간에 일어나도 안전

        for (int i = 0; i < snapshot.Length; i++)
        {
            var callback = snapshot[i];

            // 파괴된 유니티 오브젝트의 콜백은 제거하고 건너뜀
            if (callback.Target is UnityEngine.Object obj && obj == null)
            {
                list.Remove(callback);
                continue;
            }

            // 구독자 하나의 예외가 전체 Publish를 막지 않도록 보호
            try
            {
                callback.Invoke(eventData);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[EventBus] {typeof(T).Name} 처리 중 예외: {ex}");
            }
        }
    }

    // 모든 구독 초기화 (DontDestroyOnLoad 구독자도 지워지니 씬 전환 때는 주의)
    // 도메인 리로드를 끈 Enter Play Mode 대비로 플레이 시작 시에도 호출됨
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Clear()
    {
        _subscribers.Clear();
    }
}