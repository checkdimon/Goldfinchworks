
using System.Linq;
using UnityEngine;

public class GasAnalyzerController : Pickable
{
    private const string DZNotFoundText = "DZ not found!";

    [Header("References")]
    [SerializeField] private GasAnalyzer gasAnalyzer;
    [SerializeField] private Probe probe;
    [SerializeField] private Wire wire;

    private bool isOn => gasAnalyzer.IsOn;

    private void Update()
    {
        if (isOn)
        {
            UpdateDisplay();
        }

        wire.SetPoints(gasAnalyzer.transform, probe.transform);
    }

    private void UpdateDisplay()
    {
        var nearestDZ = GetNearDangerZone();
        if (nearestDZ == null)
        {
            gasAnalyzer.SetText(DZNotFoundText);
            return;
        }
        var distance = Vector3.Distance(probe.transform.position, nearestDZ.transform.position);
        var text = "Distance:" + distance.ToString("F2") + " m";
        gasAnalyzer.SetText(text);
    }

    private GameObject GetNearDangerZone()
    {
        GameObject[] dangerZones = GameObject.FindGameObjectsWithTag("DangerZone");
        var nearestDZ = dangerZones.OrderBy(x => Vector3.Distance(probe.transform.position, x.transform.position)).FirstOrDefault();
        return nearestDZ;
    }
}
