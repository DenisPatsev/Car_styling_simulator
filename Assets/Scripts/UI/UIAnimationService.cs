using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public static class UIAnimationService
{
    public static IEnumerator FadeIn(VisualElement element, float duration)
    {
        float timer = 0f;
        element.style.opacity = 1f;

        while (timer <= duration)
        {
            timer += Time.deltaTime;
            
            element.style.opacity = 1 - timer / duration;
            
            yield return null;
        }
    } 
    
    public static IEnumerator FadeOut(VisualElement element, float duration)
    {
        float timer = 0f;
        element.style.opacity = 0f;

        while (timer <= duration)
        {
            timer += Time.deltaTime;
            
            element.style.opacity = timer / duration;
            
            yield return null;
        }
    }

    public static IEnumerator Slide(VisualElement element, Vector2 startPos, float speed)
    {
        Vector2 targetPos = new Vector2(element.resolvedStyle.left, element.resolvedStyle.top);
        
        element.style.left = startPos.x;
        element.style.top = startPos.y;
        
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        
        float currentXPos = element.resolvedStyle.left;
        float currentYPos = element.resolvedStyle.top;

        while (Vector2.Distance(new Vector2(element.resolvedStyle.left, element.resolvedStyle.top), targetPos) >= 0.01f)
        {
            currentXPos = Mathf.Lerp(currentXPos, targetPos.x, speed * Time.deltaTime);
            currentYPos = Mathf.Lerp(currentYPos, targetPos.y, speed * Time.deltaTime);
            
            element.style.left = currentXPos;
            element.style.top = currentYPos;
            
            yield return null;
        }
    }
}
