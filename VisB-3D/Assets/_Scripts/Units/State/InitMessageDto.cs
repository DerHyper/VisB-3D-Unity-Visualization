using System;
using System.Collections.Generic;

/// <summary>
/// A data transfer object that carries information used for initializing
/// the Unity scene. 
/// </summary>
[Serializable]
public class InitMessageDto {
    public string mainModelLocation;
    public List<string> modelLocations;
    
    public InitMessageDto(string mainModelLocation, List<string> modelLocations) {
        this.mainModelLocation = mainModelLocation;
        this.modelLocations = modelLocations;
    }
}