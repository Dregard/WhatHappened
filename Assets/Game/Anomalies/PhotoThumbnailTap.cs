using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Anomalies
{
    /// <summary>Forwards a tap on the HUD original thumbnail to the search view; the thumbnail is not a child of the view, so its clicks would otherwise reach no handler.</summary>
    public sealed class PhotoThumbnailTap : MonoBehaviour, IPointerClickHandler
    {
        private Action _onTap;

        /// <summary>Sets the action invoked by each tap on the thumbnail or its frame.</summary>
        public void Bind(Action onTap)
        {
            _onTap = onTap;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            _onTap?.Invoke();
        }
    }
}
