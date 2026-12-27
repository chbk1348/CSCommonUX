param([string]$managed = 'E:\SteamLibrary\steamapps\common\Cities_Skylines\Cities_Data\Managed')
$ErrorActionPreference = 'Stop'
$unity = Join-Path $managed 'UnityEngine.dll'
[void][Reflection.Assembly]::LoadFrom($unity)
# Run the production hit test with simulated game state and real Unity rectangles.
$src = [IO.File]::ReadAllText((Join-Path $PSScriptRoot '../CSModern/UI/InputBlocker.cs'))
$start = $src.IndexOf('public static bool BlocksMap(')
$end = $src.IndexOf('        ///', $start)
$methods = $src.Substring($start, $end - $start)
Add-Type -ReferencedAssemblies $unity -TypeDefinition @"
using System;
using System.Collections.Generic;
using UnityEngine;
public class MapInputChecks {
    static bool modal, shared;
    static class Cursor { public static bool visible = true; }
    static class Input { public static Vector2 mousePosition; }
    static class Draw { public static float S; }
    static class Screen { public static int width, height; }
    class UIView {
        public static bool HasModalInput() { return modal; }
        public static UIView GetAView() { return view; }
        public UIView uiCamera { get { return this; } }
        public bool enabled;
    }
    static UIView view = new UIView();
    static int used;
    static List<Rect> logicals = new List<Rect>();
    static Dictionary<string,List<Rect>> rects = new Dictionary<string,List<Rect>>();
    static bool Shared() { return shared; }
    $methods
    static void Check(bool ok, string label) { if (!ok) throw new Exception(label); }
    public static void Run() {
        foreach (int h in new int[] { 720, 1080, 1440, 2160 }) {
            Screen.height = h; Screen.width = h * 16 / 9; Draw.S = h / 1080f;
            shared = false; view.enabled = false;
            logicals.Clear(); logicals.Add(new Rect(400,14,1120,124)); used = 1;
            logicals.Add(new Rect(0,700,1920,380)); // unused panel from a prior frame
            for (int y = 0; y < h * 0.3f; y++) {
                Input.mousePosition = new Vector2(Screen.width / 2, y);
                Check(!BlocksMap(true), "stale hover on map");
            }
            Input.mousePosition = new Vector2(960,1000) * Draw.S;
            Check(BlocksMap(false), "toolbar");
            shared = true;
            rects["hub"] = new List<Rect> { new Rect(900,940,120,100) };
            Input.mousePosition = new Vector2(960,90) * Draw.S;
            Check(BlocksMap(false), "other mod button");
            rects.Clear();
            Check(!BlocksMap(true), "closed panel");
            modal = true; Check(BlocksMap(false), "modal"); modal = false;
            Cursor.visible = false; Check(BlocksMap(false), "hidden cursor"); Cursor.visible = true;
            Input.mousePosition = new Vector2(-1,0); Check(BlocksMap(false), "outside");
            Input.mousePosition = new Vector2(0,0);
            view.enabled = true;
            Check(BlocksMap(true) && !BlocksMap(false), "visible game UI");
        }
    }
}
"@
[MapInputChecks]::Run()
'Map input checks passed'
