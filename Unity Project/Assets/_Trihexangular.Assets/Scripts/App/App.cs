using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public static class App {
    /*
    private static LoggingManager _LOG;


    public static LoggingManager Logging {
        get {if(_LOG == null) _LOG = GameObject.Find("LoggingManager").GetComponent<LoggingManager>();return _LOG;}
    
    }
*/  
    private static RoverManager _Rover;
    private static AppUtilities _Utils;
    private static ContextMenuManager _CONT;

    public static RoverManager Rover{
        get {if(_Rover == null) _Rover = GameObject.Find("RoverManager").GetComponent<RoverManager>();return _Rover;}
    }
    public static AppUtilities Utils{
        get {if(_Utils == null) _Utils = GameObject.Find("AppUtilities").GetComponent<AppUtilities>();return _Utils;}
    }
    public static ContextMenuManager ContextMenu{
        get {if(_CONT == null) _CONT = GameObject.Find("ContextMenuManager").GetComponent<ContextMenuManager>();return _CONT;}
    }
    public static string GetPath(){
        return Application.persistentDataPath;
    }



}