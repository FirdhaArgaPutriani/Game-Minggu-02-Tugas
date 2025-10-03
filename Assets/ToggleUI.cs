using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class ToggleUI : MonoBehaviour
{
	private string currentDifficulty = "MI";
	private Toggle toggleMI;
	private Toggle toggleIT;

	private void Start()
	{
		toggleMI = transform.Find("Toggle_MI").GetComponent<Toggle>();
		toggleIT = transform.Find("Toggle_IT").GetComponent<Toggle>();
	}

	public void PrintNewGroupValue(Toggle sender)
	{
		if (sender.isOn)
		{
			currentDifficulty = sender.tag;
			print("option changed to = " + currentDifficulty);

			if (sender.tag == "MI")
			{
				toggleIT.isOn = false;
			}
			else if (sender.tag == "IT")
			{
				toggleMI.isOn = false;
			}
		}
	}
}
