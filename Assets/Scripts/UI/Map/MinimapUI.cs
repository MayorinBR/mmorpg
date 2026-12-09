using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Project.Maps;
using Project.CameraSystem;

namespace Project.UI
{
    /// <summary>
    /// Always-visible HUD minimap. Shows the current map's captured picture (<see cref="MapDefinition.Thumbnail"/>)
    /// scrolling under a fixed player cursor at the center, so the player is always in the middle and nothing live
    /// (other players, enemies, spells) is drawn. The picture is placed from the world area it was captured over
    /// (<see cref="MapDefinition.ThumbnailCenter"/> and <see cref="MapDefinition.ThumbnailSideLength"/>). Warp portals
    /// (<see cref="MinimapMarkerType.Warp"/>) are drawn as fixed icons on the picture, since they are part of the map.
    /// The whole
    /// <see cref="mapContent"/> rotates with the camera's yaw
    /// (<see cref="IsometricCameraController.CurrentYaw"/>) so it works as a compass: a "North" icon placed as a fixed
    /// child of <see cref="mapContent"/> orbits the rim as the camera turns. Distinct from
    /// <see cref="WorldMapWindowUI"/>, which is the toggleable, non-rotating full-map grid. The picture is reloaded on
    /// every <see cref="CurrentMapTracker.MapChanged"/>, since a map change fully reloads the scene (see
    /// <c>MapTransitionService</c>).
    /// The view zooms through <see cref="zoomLevels"/> with the mouse wheel while the pointer is over the minimap,
    /// or with the zoom buttons. A level of 1 is the closest view; a level of 2 shows twice as much of the map.
    /// </summary>
    public class MinimapUI : MonoBehaviour, IScrollHandler
    {
        [SerializeField] private Transform player;
        [SerializeField] private RectTransform mapContent;
        [SerializeField] private RawImage mapImage;
        [Tooltip("Pixels per world unit at zoom level 1, the closest view.")]
        [SerializeField] private float worldUnitsToPixels = 10f;

        [SerializeField] private float warpIconSize = 12f;

        [Tooltip("How much of the map each zoom step shows, from the closest view to the widest. 2 shows twice the area width of 1.")]
        [SerializeField] private float[] zoomLevels = { 1f, 1.5f, 2f, 2.5f, 3f, 3.5f, 4f, 4.5f, 5f };
        [SerializeField] private Button zoomInButton;
        [SerializeField] private Button zoomOutButton;

        private readonly List<WarpIcon> warpIcons = new();
        private MapDefinition map;
        private bool hasPicture;
        private int zoomIndex;

        private readonly struct WarpIcon
        {
            public WarpIcon(RectTransform rect, Vector3 worldPosition)
            {
                Rect = rect;
                WorldPosition = worldPosition;
            }

            public RectTransform Rect { get; }
            public Vector3 WorldPosition { get; }
        }

        private float PixelsPerWorldUnit => worldUnitsToPixels / zoomLevels[zoomIndex];

        private void Start()
        {
            zoomInButton?.onClick.AddListener(ZoomIn);
            zoomOutButton?.onClick.AddListener(ZoomOut);
            RefreshZoomButtons();
            ApplyMap(CurrentMapTracker.Current);
            CurrentMapTracker.MapChanged += ApplyMap;
        }

        private void OnDestroy()
        {
            CurrentMapTracker.MapChanged -= ApplyMap;
            zoomInButton?.onClick.RemoveListener(ZoomIn);
            zoomOutButton?.onClick.RemoveListener(ZoomOut);
        }

        private void OnValidate()
        {
            if (zoomLevels == null || zoomLevels.Length == 0)
            {
                zoomLevels = new[] { 1f };
            }
        }

        /// <summary>
        /// Zooms in when the wheel scrolls up and out when it scrolls down, while the pointer is over the minimap.
        /// </summary>
        /// <param name="eventData">The scroll event, whose vertical delta gives the direction.</param>
        public void OnScroll(PointerEventData eventData)
        {
            if (eventData.scrollDelta.y > 0f)
            {
                ZoomIn();
            }
            else if (eventData.scrollDelta.y < 0f)
            {
                ZoomOut();
            }
        }

        /// <summary>Moves one zoom level closer, down to the first entry of <see cref="zoomLevels"/>.</summary>
        public void ZoomIn()
        {
            SetZoomIndex(zoomIndex - 1);
        }

        /// <summary>Moves one zoom level wider, up to the last entry of <see cref="zoomLevels"/>.</summary>
        public void ZoomOut()
        {
            SetZoomIndex(zoomIndex + 1);
        }

        private void SetZoomIndex(int index)
        {
            index = Mathf.Clamp(index, 0, zoomLevels.Length - 1);

            if (index == zoomIndex)
            {
                return;
            }

            zoomIndex = index;
            RefreshZoomButtons();
            LayOutPicture();
        }

        private void RefreshZoomButtons()
        {
            if (zoomInButton != null)
            {
                zoomInButton.interactable = zoomIndex > 0;
            }

            if (zoomOutButton != null)
            {
                zoomOutButton.interactable = zoomIndex < zoomLevels.Length - 1;
            }
        }

        /// <summary>
        /// Shows the given map's picture, or hides the picture when the map has none or its captured area is unknown.
        /// </summary>
        /// <param name="newMap">The map the player is now on.</param>
        private void ApplyMap(MapDefinition newMap)
        {
            map = newMap;
            hasPicture = map != null && map.Thumbnail != null && map.ThumbnailSideLength > 0f;
            mapImage.enabled = hasPicture;

            if (hasPicture)
            {
                mapImage.texture = map.Thumbnail.texture;
            }

            PlaceWarpIcons();
            LayOutPicture();
        }

        /// <summary>
        /// Sizes the picture and places the warp icons for the current zoom level.
        /// </summary>
        private void LayOutPicture()
        {
            if (!hasPicture)
            {
                return;
            }

            mapImage.rectTransform.sizeDelta = Vector2.one * (map.ThumbnailSideLength * PixelsPerWorldUnit);

            foreach (var icon in warpIcons)
            {
                icon.Rect.anchoredPosition = new Vector2(icon.WorldPosition.x - map.ThumbnailCenter.x, icon.WorldPosition.z - map.ThumbnailCenter.y) * PixelsPerWorldUnit;
            }
        }

        /// <summary>
        /// Replaces the warp icons with one per warp marker in the loaded scene. <see cref="LayOutPicture"/> positions them.
        /// </summary>
        private void PlaceWarpIcons()
        {
            foreach (var icon in warpIcons)
            {
                Destroy(icon.Rect.gameObject);
            }

            warpIcons.Clear();

            if (!hasPicture)
            {
                return;
            }

            foreach (var source in FindObjectsByType<MinimapMarkerSource>(FindObjectsSortMode.None))
            {
                if (source.MarkerType != MinimapMarkerType.Warp)
                {
                    continue;
                }

                var icon = new GameObject("WarpIcon", typeof(RectTransform), typeof(Image));
                icon.transform.SetParent(mapImage.rectTransform, false);
                var image = icon.GetComponent<Image>();
                image.color = source.IconColor;
                image.raycastTarget = false;

                var rect = image.rectTransform;
                rect.sizeDelta = Vector2.one * warpIconSize;
                warpIcons.Add(new WarpIcon(rect, source.transform.position));
            }
        }

        private void Update()
        {
            if (player == null || mapContent == null)
            {
                return;
            }

            // ponytail: camera-yaw sign is a guess; flip to
            // -IsometricCameraController.Instance.CurrentYaw here if the
            // compass turns the wrong way once you see it in Play Mode.
            var camera = IsometricCameraController.Instance;
            if (camera != null)
            {
                mapContent.localEulerAngles = new Vector3(0f, 0f, camera.CurrentYaw);
            }

            if (!hasPicture)
            {
                return;
            }

            var offset = new Vector2(player.position.x - map.ThumbnailCenter.x, player.position.z - map.ThumbnailCenter.y);
            mapImage.rectTransform.anchoredPosition = -offset * PixelsPerWorldUnit;
        }
    }
}
