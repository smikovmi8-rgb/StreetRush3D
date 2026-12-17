using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class StreetRushBootstrap : MonoBehaviour
{
    void Start()
    {
        Application.targetFrameRate = 60;
        CreateLighting();
        CreateRoad();
        var player = ProceduralCar.Create("Player Car", new Vector3(0, 0.05f, -4f), new Color(0.05f, 0.65f, 1f));
        player.AddComponent<PlayerCarController>();
        var cam = new GameObject("Follow Camera").AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.fieldOfView = 62;
        cam.transform.position = new Vector3(0, 5.5f, -11f);
        cam.transform.rotation = Quaternion.Euler(17, 0, 0);
        var follow = cam.gameObject.AddComponent<FollowCamera>();
        follow.target = player.transform;

        var manager = gameObject.AddComponent<RoadTrafficManager>();
        manager.player = player.transform;
        CreateUI(player.GetComponent<PlayerCarController>());
    }

    void CreateLighting()
    {
        RenderSettings.ambientLight = new Color(.55f, .58f, .65f);
        var light = new GameObject("Sun").AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        light.transform.rotation = Quaternion.Euler(48, -28, 0);
    }

    void CreateRoad()
    {
        MakeCube("Ground", new Vector3(0, -0.45f, 20), new Vector3(60, .5f, 180), new Color(.12f,.42f,.18f));
        MakeCube("Road", new Vector3(0, -0.12f, 20), new Vector3(10, .18f, 180), new Color(.12f,.13f,.16f));
        for (int z = -60; z < 110; z += 12)
        {
            MakeCube("Center Dash L", new Vector3(-1.65f, -.015f, z), new Vector3(.12f,.025f,5.5f), Color.white);
            MakeCube("Center Dash R", new Vector3(1.65f, -.015f, z), new Vector3(.12f,.025f,5.5f), Color.white);
        }
        for (int z = -55; z < 110; z += 9)
        {
            MakeCube("Roadside Light L", new Vector3(-6, 1.5f, z), new Vector3(.18f,3f,.18f), new Color(.2f,.8f,1f));
            MakeCube("Roadside Light R", new Vector3(6, 1.5f, z), new Vector3(.18f,3f,.18f), new Color(.2f,.8f,1f));
        }
    }

    void CreateUI(PlayerCarController controller)
    {
        var canvasGO = new GameObject("Mobile UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        if (FindObjectOfType<EventSystem>() == null) new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        AddButton(canvas.transform, "◀", new Vector2(.18f,.12f), controller, -1);
        AddButton(canvas.transform, "▶", new Vector2(.82f,.12f), controller, 1);
        var title = new GameObject("HUD", typeof(RectTransform), typeof(Text));
        title.transform.SetParent(canvas.transform, false);
        var rt = title.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(.05f,.91f); rt.anchorMax = new Vector2(.95f,.99f);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        var txt = title.GetComponent<Text>();
        txt.text = "STREET RUSH 3D     •     DRIVE";
        txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        txt.fontSize = 38; txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
    }

    void AddButton(Transform parent, string label, Vector2 anchor, PlayerCarController controller, int direction)
    {
        var go = new GameObject("Steer " + label, typeof(RectTransform), typeof(Image), typeof(Button), typeof(EventTrigger));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor; rt.sizeDelta = new Vector2(190,190);
        var image = go.GetComponent<Image>(); image.color = new Color(.05f,.12f,.2f,.72f);
        var button = go.GetComponent<Button>();
        button.onClick.AddListener(() => controller.Steer(direction));
        var textGO = new GameObject("Label", typeof(RectTransform), typeof(Text));
        textGO.transform.SetParent(go.transform, false);
        var tr = textGO.GetComponent<RectTransform>(); tr.anchorMin=Vector2.zero; tr.anchorMax=Vector2.one; tr.offsetMin=tr.offsetMax=Vector2.zero;
        var t = textGO.GetComponent<Text>(); t.text=label; t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");
        t.fontSize=90; t.alignment=TextAnchor.MiddleCenter; t.color=Color.white;
    }

    GameObject MakeCube(string n, Vector3 p, Vector3 s, Color c)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name=n; go.transform.position=p; go.transform.localScale=s;
        go.GetComponent<Renderer>().material = new Material(Shader.Find("Standard"));
        go.GetComponent<Renderer>().material.color=c;
        return go;
    }
}
