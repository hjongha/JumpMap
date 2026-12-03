using UnityEngine;

public class CharacterShowcase : MonoBehaviour
{
    // 0 for Aj, 1 for Amy
    public int index = 0;

    private void OnMouseDown()
    {
        SelectionManager.Instance.SelectCharacter(index);
    }
}