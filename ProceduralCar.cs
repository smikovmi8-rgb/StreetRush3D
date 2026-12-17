using UnityEngine;

public static class ProceduralCar
{
    public static GameObject Create(string name, Vector3 position, Color paint)
    {
        var root = new GameObject(name);
        root.transform.position = position;
        MakePart(root.transform, "Body", new Vector3(0,.55f,0), new Vector3(1.65f,.55f,3.1f), paint);
        MakePart(root.transform, "Cabin", new Vector3(0,1.02f,.15f), new Vector3(1.25f,.62f,1.55f), new Color(.08f,.16f,.22f));
        MakePart(root.transform, "Front Glass", new Vector3(0,1.08f,.98f), new Vector3(1.05f,.38f,.08f), new Color(.25f,.75f,.9f));
        MakePart(root.transform, "Rear Glass", new Vector3(0,1.08f,-.68f), new Vector3(1.05f,.38f,.08f), new Color(.18f,.45f,.58f));
        for (int side=-1; side<=1; side+=2)
        for (int z=-1; z<=1; z+=2)
        {
            var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name="Wheel"; wheel.transform.SetParent(root.transform);
            wheel.transform.localPosition = new Vector3(side*.86f,.38f,z*1.02f);
            wheel.transform.localRotation = Quaternion.Euler(0,0,90);
            wheel.transform.localScale = new Vector3(.34f,.18f,.34f);
            wheel.GetComponent<Renderer>().material.color = new Color(.025f,.025f,.03f);
        }
        MakePart(root.transform,"Front Bumper",new Vector3(0,.36f,1.58f),new Vector3(1.5f,.18f,.12f),Color.black);
        MakePart(root.transform,"Rear Bumper",new Vector3(0,.36f,-1.58f),new Vector3(1.5f,.18f,.12f),Color.black);
        MakePart(root.transform,"Left Headlight",new Vector3(-.48f,.62f,1.57f),new Vector3(.28f,.16f,.06f),new Color(1f,.95f,.68f));
        MakePart(root.transform,"Right Headlight",new Vector3(.48f,.62f,1.57f),new Vector3(.28f,.16f,.06f),new Color(1f,.95f,.68f));
        return root;
    }

    static void MakePart(Transform parent,string n,Vector3 p,Vector3 s,Color c)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name=n; go.transform.SetParent(parent,false); go.transform.localPosition=p; go.transform.localScale=s;
        var mat=new Material(Shader.Find("Standard")); mat.color=c;
        go.GetComponent<Renderer>().material=mat;
    }
}
