if(UnityEditor.EditorApplication.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty) return "NO";
string D=UnityEngine.Application.dataPath+"/../Herramientas/salida/notas/", r="";
foreach(var e in new (string esc,string sal,float x0,float x1,float z0,float z1)[]{("Nivel00_Intro","intro",-9,9,-6,96),("Nivel01_Bosque","nivel1",-10,17,-4,300),("Nivel02_Copas","nivel2",-13,13,-8,264)}){
 UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Juego/Escenas/"+e.esc+".unity"); const int px=26; const float T=16; int w=(int)((e.x1-e.x0)*px),h=(int)(T*px),n=(int)System.Math.Ceiling((e.z1-e.z0)/T);
 foreach(var q in UnityEngine.Object.FindObjectsByType<IntrepidBall.Crecer>()) if(q.hojas!=null) q.hojas.gameObject.SetActive(false);
 UnityEngine.Object.FindAnyObjectByType<IntrepidBall.Ambiente>().Aplicar();
 var g=new UnityEngine.GameObject("tmp"){hideFlags=UnityEngine.HideFlags.HideAndDontSave}; var c=g.AddComponent<UnityEngine.Camera>(); c.CopyFrom(UnityEngine.Camera.main); c.orthographic=true; c.orthographicSize=T/2; c.farClipPlane=90; c.aspect=(float)w/h;
 var rt=new UnityEngine.RenderTexture(w,h,24,UnityEngine.RenderTextureFormat.ARGB32,UnityEngine.RenderTextureReadWrite.sRGB){antiAliasing=4}; var t=new UnityEngine.Texture2D(w,h*n,UnityEngine.TextureFormat.RGB24,false); c.targetTexture=rt;
 for(int i=0;i<n;i++){ var p=new UnityEngine.Vector3((e.x0+e.x1)/2,45,e.z0+(i+.5f)*T); UnityEngine.Shader.SetGlobalVector("_IBBola",new UnityEngine.Vector3(p.x,0,p.z)); c.transform.SetPositionAndRotation(p,UnityEngine.Quaternion.Euler(90,0,0)); c.Render(); UnityEngine.RenderTexture.active=rt; t.ReadPixels(new UnityEngine.Rect(0,0,w,h),0,i*h); }
 t.Apply(); UnityEngine.RenderTexture.active=null; c.targetTexture=null; UnityEngine.Object.DestroyImmediate(g); System.IO.File.WriteAllBytes(D+e.sal+".png",t.EncodeToPNG()); r+=e.sal+" "+w+"x"+h*n+" "; }
UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Juego/Escenas/Arranque.unity"); return r;
