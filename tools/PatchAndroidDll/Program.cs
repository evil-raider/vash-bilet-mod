using System;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class Program
{
	static void Main(string[] args)
	{
		string dllsDir = Path.GetFullPath(args.Length > 0 ? args[0] : "work/dlls");
		string inputDll = Path.Combine(dllsDir, "TransportMobileClient.Android.dll");
		string outputDll = Path.GetFullPath(args.Length > 1 ? args[1] : "work/patched_android.dll");

		var resolver = new DefaultAssemblyResolver();
		resolver.AddSearchDirectory(dllsDir);

		using var asm = AssemblyDefinition.ReadAssembly(inputDll, new ReaderParameters { AssemblyResolver = resolver });
		var mod = asm.MainModule;

		var mscorlibAsm = resolver.Resolve(AssemblyNameReference.Parse("mscorlib"));
		var mscorlibMod = mscorlibAsm.MainModule;

		var previewType = mod.Types.First(t => t.FullName == "TransportMobileClient.Droid.Controls.QrCodeScanning.AndroidQrCodePreview");

		// Resolve existing types/methods from existing references in module
		var processCameraProviderType = mod.GetTypeReferences().First(t => t.FullName == "AndroidX.Camera.Lifecycle.ProcessCameraProvider").Resolve();
		var imageViewType = mod.GetTypeReferences().First(t => t.FullName == "Android.Widget.ImageView").Resolve();
		var viewType = mod.GetTypeReferences().First(t => t.FullName == "Android.Views.View").Resolve();
		var viewStatesType = mod.GetTypeReferences().First(t => t.FullName == "Android.Views.ViewStates").Resolve();
		var useCaseType = mod.GetTypeReferences().First(t => t.FullName == "AndroidX.Camera.Core.UseCase").Resolve();
		var lifecycleOwnerType = mod.GetTypeReferences().First(t => t.FullName == "AndroidX.Lifecycle.ILifecycleOwner").Resolve();
		var cameraSelectorType = mod.GetTypeReferences().First(t => t.FullName == "AndroidX.Camera.Core.CameraSelector").Resolve();

		var dateTimeType = mscorlibMod.Types.First(t => t.FullName == "System.DateTime");
		var getUtcNowMethod = mod.ImportReference(dateTimeType.Methods.First(m => m.Name == "get_UtcNow"));
		var getTicksMethod = mod.ImportReference(dateTimeType.Methods.First(m => m.Name == "get_Ticks"));
		var stringEqualsMethod = mod.ImportReference(mscorlibMod.Types.First(t => t.FullName == "System.String").Methods.First(m => m.Name == "Equals" && m.Parameters.Count == 2 && m.Parameters[0].ParameterType.MetadataType == MetadataType.String && m.Parameters[1].ParameterType.MetadataType == MetadataType.String));
		var stringOpEqMethod = mod.ImportReference(mscorlibMod.Types.First(t => t.FullName == "System.String").Methods.First(m => m.Name == "op_Equality"));
		var objectTypeRef = mod.ImportReference(mscorlibMod.Types.First(t => t.FullName == "System.Object"));
		var exceptionTypeRef = mod.ImportReference(mscorlibMod.Types.First(t => t.FullName == "System.Exception"));

		var setVisibilityMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "set_Visibility"));
		var setOnTouchListenerMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "SetOnTouchListener"));
		var getWidthMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "get_Width"));
		var getHeightMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "get_Height"));
		var getLeftMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "get_Left"));
		var getTopMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "get_Top"));
		var getRightMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "get_Right"));
		var getBottomMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "get_Bottom"));
		var measureMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "Measure" && m.Parameters.Count == 2));
		var layoutMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "Layout" && m.Parameters.Count == 4));
		var postMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "Post" && m.Parameters.Count == 1 && m.Parameters[0].ParameterType.Name == "IRunnable"));
		var postDelayedMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "PostDelayed" && m.Parameters.Count == 2 && m.Parameters[0].ParameterType.Name == "IRunnable"));

		var measureSpecType = viewType.NestedTypes.First(t => t.Name == "MeasureSpec");
		var makeMeasureSpecMethod = mod.ImportReference(measureSpecType.Methods.First(m => m.Name == "MakeMeasureSpec" && m.Parameters.Count == 2));

		var monoAndroidMod = viewType.Module;
		var viewGroupType = monoAndroidMod.Types.First(t => t.FullName == "Android.Views.ViewGroup");
		var addChildViewAddedMethod = mod.ImportReference(viewGroupType.Methods.First(m => m.Name == "add_ChildViewAdded"));
		var childViewAddedArgsType = viewGroupType.NestedTypes.First(t => t.Name == "ChildViewAddedEventArgs");
		var childViewAddedArgsRef = mod.ImportReference(childViewAddedArgsType);

		var eventHandlerOpenType = mscorlibMod.Types.First(t => t.FullName == "System.EventHandler`1");
		var eventHandlerClosedType = new GenericInstanceType(mod.ImportReference(eventHandlerOpenType));
		eventHandlerClosedType.GenericArguments.Add(childViewAddedArgsRef);
		var eventHandlerCtor = new MethodReference(".ctor", mod.TypeSystem.Void, eventHandlerClosedType)
		{
			HasThis = true,
			Parameters = { new ParameterDefinition(mod.TypeSystem.Object), new ParameterDefinition(mod.TypeSystem.IntPtr) }
		};

		var actionType = mscorlibMod.Types.First(t => t.FullName == "System.Action");
		var actionCtor = mod.ImportReference(actionType.Methods.First(m => m.IsConstructor && m.Parameters.Count == 2));
		var runnableType = monoAndroidMod.Types.First(t => t.FullName == "Java.Lang.Runnable");
		var runnableCtor = mod.ImportReference(runnableType.Methods.First(m => m.IsConstructor && m.Parameters.Count == 1 && m.Parameters[0].ParameterType.FullName == "System.Action"));

		var unbindMethod = mod.ImportReference(processCameraProviderType.Methods.First(m => m.Name == "Unbind" && m.Parameters.Count == 1));
		var bindToLifecycleMethod = mod.ImportReference(processCameraProviderType.Methods.First(m => m.Name == "BindToLifecycle" && m.Parameters.Count == 3));
		var useCaseRef = mod.ImportReference(useCaseType);
		var useCaseArrayRef = new ArrayType(useCaseRef);

		var essentialsAsm = resolver.Resolve(AssemblyNameReference.Parse("Xamarin.Essentials"));
		var platformType = essentialsAsm.MainModule.Types.First(t => t.FullName == "Xamarin.Essentials.Platform");
		var getCurrentActivityMethod = mod.ImportReference(platformType.Methods.First(m => m.Name == "get_CurrentActivity"));

		var cameraViewAsm = resolver.Resolve(AssemblyNameReference.Parse("Xamarin.AndroidX.Camera.View"));
		var previewViewType = cameraViewAsm.MainModule.Types.First(t => t.FullName == "AndroidX.Camera.View.PreviewView");
		var implModeType = previewViewType.NestedTypes.First(t => t.Name == "ImplementationMode");
		var getCompatibleModeMethod = mod.ImportReference(implModeType.Methods.First(m => m.Name == "get_Compatible"));
		var setImplementationModeMethod = mod.ImportReference(previewViewType.Methods.First(m => m.Name == "SetImplementationMode"));

		// Existing fields on AndroidQrCodePreview
		var fPreviewView = previewType.Fields.First(f => f.Name == "_previewView");
		var fTopText = previewType.Fields.First(f => f.Name == "_topText");
		var fBottomText = previewType.Fields.First(f => f.Name == "_bottomText");
		var fFlashlight = previewType.Fields.First(f => f.Name == "_flashlight");
		var fCameraExecutor = previewType.Fields.First(f => f.Name == "_cameraExecutor");
		var fCamera = previewType.Fields.First(f => f.Name == "_camera");
		var fOnBarcodeScanned = previewType.Fields.First(f => f.Name == "OnBarcodeScanned");

		// Add new fields
		var fIsMiniMode = new FieldDefinition("_isMiniMode", FieldAttributes.Private, mod.TypeSystem.Boolean);
		var fDisposed = new FieldDefinition("_disposed", FieldAttributes.Private, mod.TypeSystem.Boolean);
		var fCameraProvider = new FieldDefinition("_cameraProvider", FieldAttributes.Private, mod.ImportReference(processCameraProviderType));
		var fBoundUseCases = new FieldDefinition("_boundUseCases", FieldAttributes.Private, useCaseArrayRef);
		var fQrFrame = new FieldDefinition("_qrFrame", FieldAttributes.Private, mod.ImportReference(imageViewType));
		var fLastMiniScanTicks = new FieldDefinition("_lastMiniScanTicks", FieldAttributes.Private, mod.TypeSystem.Int64);
		var fLastMiniScanCode = new FieldDefinition("_lastMiniScanCode", FieldAttributes.Private, mod.TypeSystem.String);

		previewType.Fields.Add(fIsMiniMode);
		previewType.Fields.Add(fDisposed);
		previewType.Fields.Add(fCameraProvider);
		previewType.Fields.Add(fBoundUseCases);
		previewType.Fields.Add(fQrFrame);
		previewType.Fields.Add(fLastMiniScanTicks);
		previewType.Fields.Add(fLastMiniScanCode);

		// Add helper method ForceRelayout() to fix Xamarin.Forms swallowing requestLayout() when CameraX adds TextureView/SurfaceView
		var forceRelayoutMethod = new MethodDefinition("ForceRelayout", MethodAttributes.Private | MethodAttributes.HideBySig, mod.TypeSystem.Void);
		{
			forceRelayoutMethod.Body.InitLocals = true;
			var vW = new VariableDefinition(mod.TypeSystem.Int32);
			var vH = new VariableDefinition(mod.TypeSystem.Int32);
			forceRelayoutMethod.Body.Variables.Add(vW);
			forceRelayoutMethod.Body.Variables.Add(vH);
			var il = forceRelayoutMethod.Body.GetILProcessor();
			var lRet = il.Create(OpCodes.Ret);

			// if (_disposed) return;
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fDisposed));
			il.Append(il.Create(OpCodes.Brtrue_S, lRet));

			// int w = Width; int h = Height;
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Callvirt, getWidthMethod));
			il.Append(il.Create(OpCodes.Stloc_0));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Callvirt, getHeightMethod));
			il.Append(il.Create(OpCodes.Stloc_1));

			// if (w <= 0 || h <= 0) return;
			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Ble_S, lRet));
			il.Append(il.Create(OpCodes.Ldloc_1));
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Ble_S, lRet));

			// Measure(MeasureSpec.MakeMeasureSpec(w, Exactly), MeasureSpec.MakeMeasureSpec(h, Exactly));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Ldc_I4, 0x40000000));
			il.Append(il.Create(OpCodes.Call, makeMeasureSpecMethod));
			il.Append(il.Create(OpCodes.Ldloc_1));
			il.Append(il.Create(OpCodes.Ldc_I4, 0x40000000));
			il.Append(il.Create(OpCodes.Call, makeMeasureSpecMethod));
			il.Append(il.Create(OpCodes.Callvirt, measureMethod));

			// Layout(Left, Top, Right, Bottom);
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Callvirt, getLeftMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Callvirt, getTopMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Callvirt, getRightMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Callvirt, getBottomMethod));
			il.Append(il.Create(OpCodes.Callvirt, layoutMethod));

			il.Append(lRet);
		}
		previewType.Methods.Add(forceRelayoutMethod);

		// Add OnPreviewChildAdded(object sender, ViewGroup.ChildViewAddedEventArgs e)
		var onPreviewChildAddedMethod = new MethodDefinition("OnPreviewChildAdded", MethodAttributes.Private | MethodAttributes.HideBySig, mod.TypeSystem.Void);
		onPreviewChildAddedMethod.Parameters.Add(new ParameterDefinition("sender", ParameterAttributes.None, objectTypeRef));
		onPreviewChildAddedMethod.Parameters.Add(new ParameterDefinition("e", ParameterAttributes.None, childViewAddedArgsRef));
		{
			var il = onPreviewChildAddedMethod.Body.GetILProcessor();
			var lRet = il.Create(OpCodes.Ret);
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fDisposed));
			il.Append(il.Create(OpCodes.Brtrue_S, lRet));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldftn, forceRelayoutMethod));
			il.Append(il.Create(OpCodes.Newobj, actionCtor));
			il.Append(il.Create(OpCodes.Newobj, runnableCtor));
			il.Append(il.Create(OpCodes.Callvirt, postMethod));
			il.Append(il.Create(OpCodes.Pop));
			il.Append(lRet);
		}
		previewType.Methods.Add(onPreviewChildAddedMethod);

		// 1. Patch BindControls: also find _qrFrame (2131231144) and hook _previewView.ChildViewAdded
		var bindControls = previewType.Methods.First(m => m.Name == "BindControls");
		{
			var findImageViewRef = bindControls.Body.Instructions
				.Select(i => i.Operand as MethodReference)
				.First(mr => mr != null && mr.Name == "FindViewById" && mr.FullName.Contains("ImageView"));
			var il = bindControls.Body.GetILProcessor();
			var ret = bindControls.Body.Instructions.Last();
			il.InsertBefore(ret, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ret, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ret, il.Create(OpCodes.Ldc_I4, 2131231144));
			il.InsertBefore(ret, il.Create(OpCodes.Call, findImageViewRef));
			il.InsertBefore(ret, il.Create(OpCodes.Stfld, fQrFrame));

			// _previewView.ChildViewAdded += OnPreviewChildAdded;
			il.InsertBefore(ret, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ret, il.Create(OpCodes.Ldfld, fPreviewView));
			il.InsertBefore(ret, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ret, il.Create(OpCodes.Ldftn, onPreviewChildAddedMethod));
			il.InsertBefore(ret, il.Create(OpCodes.Newobj, eventHandlerCtor));
			il.InsertBefore(ret, il.Create(OpCodes.Callvirt, addChildViewAddedMethod));
		}

		// 2. Patch set_TopText: intercept "__MINI__"
		var setTopText = previewType.Methods.First(m => m.Name == "set_TopText");
		{
			var origSetText = setTopText.Body.Instructions
				.Select(i => i.Operand as MethodReference)
				.First(mr => mr != null && mr.Name == "set_Text");
			var il = setTopText.Body.GetILProcessor();
			il.Body.Instructions.Clear();
			il.Body.ExceptionHandlers.Clear();
			il.Body.Variables.Clear();

			var normalLabel = il.Create(OpCodes.Ldarg_0);
			var skipQrFrameLabel = il.Create(OpCodes.Ldarg_0);
			var skipFlashLabel = il.Create(OpCodes.Ldarg_0);
			var skipTouchLabel = il.Create(OpCodes.Ret);

			il.Append(il.Create(OpCodes.Ldarg_1));
			il.Append(il.Create(OpCodes.Ldstr, "__MINI__"));
			il.Append(il.Create(OpCodes.Call, stringOpEqMethod));
			il.Append(il.Create(OpCodes.Brfalse_S, normalLabel));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldc_I4_1));
			il.Append(il.Create(OpCodes.Stfld, fIsMiniMode));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fTopText));
			il.Append(il.Create(OpCodes.Ldc_I4_8));
			il.Append(il.Create(OpCodes.Callvirt, setVisibilityMethod));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fBottomText));
			il.Append(il.Create(OpCodes.Ldc_I4_8));
			il.Append(il.Create(OpCodes.Callvirt, setVisibilityMethod));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fQrFrame));
			il.Append(il.Create(OpCodes.Brfalse_S, skipQrFrameLabel));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fQrFrame));
			il.Append(il.Create(OpCodes.Ldc_I4_8));
			il.Append(il.Create(OpCodes.Callvirt, setVisibilityMethod));

			il.Append(skipQrFrameLabel);
			il.Append(il.Create(OpCodes.Ldfld, fFlashlight));
			il.Append(il.Create(OpCodes.Brfalse_S, skipFlashLabel));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fFlashlight));
			il.Append(il.Create(OpCodes.Ldc_I4_8));
			il.Append(il.Create(OpCodes.Callvirt, setVisibilityMethod));

			il.Append(skipFlashLabel);
			il.Append(il.Create(OpCodes.Ldfld, fPreviewView));
			il.Append(il.Create(OpCodes.Brfalse_S, skipTouchLabel));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fPreviewView));
			il.Append(il.Create(OpCodes.Call, getCompatibleModeMethod));
			il.Append(il.Create(OpCodes.Callvirt, setImplementationModeMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fPreviewView));
			il.Append(il.Create(OpCodes.Ldnull));
			il.Append(il.Create(OpCodes.Callvirt, setOnTouchListenerMethod));

			il.Append(skipTouchLabel);

			il.Append(normalLabel);
			il.Append(il.Create(OpCodes.Ldfld, fTopText));
			il.Append(il.Create(OpCodes.Ldarg_1));
			il.Append(il.Create(OpCodes.Callvirt, origSetText));
			il.Append(il.Create(OpCodes.Ret));
		}

		// 3. Patch set_BottomText: ignore if _isMiniMode
		var setBottomText = previewType.Methods.First(m => m.Name == "set_BottomText");
		{
			var il = setBottomText.Body.GetILProcessor();
			var first = setBottomText.Body.Instructions.First();
			il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(first, il.Create(OpCodes.Ldfld, fIsMiniMode));
			var cont = first;
			var retInstr = il.Create(OpCodes.Ret);
			il.InsertBefore(first, il.Create(OpCodes.Brfalse_S, cont));
			il.InsertBefore(first, retInstr);
		}

		// 4. Patch OnStartCameraScanning: check _disposed and store _cameraProvider
		var onStartScanning = previewType.Methods.First(m => m.Name == "OnStartCameraScanning");
		{
			var il = onStartScanning.Body.GetILProcessor();
			var first = onStartScanning.Body.Instructions.First();
			il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(first, il.Create(OpCodes.Ldfld, fDisposed));
			il.InsertBefore(first, il.Create(OpCodes.Brfalse_S, first));
			il.InsertBefore(first, il.Create(OpCodes.Ret));

			// Find stloc.1 (stores ProcessCameraProvider)
			var stloc1 = onStartScanning.Body.Instructions.First(i => i.OpCode == OpCodes.Stloc_1);
			il.InsertAfter(stloc1, il.Create(OpCodes.Stfld, fCameraProvider));
			il.InsertAfter(stloc1, il.Create(OpCodes.Ldloc_1));
			il.InsertAfter(stloc1, il.Create(OpCodes.Ldarg_0));
		}

		// 5. Patch BindCameraToLifecycle: check _disposed, use Platform.CurrentActivity instead of Context, bind 2 use cases in mini mode, skip touch/observer in mini mode
		var bindCam = previewType.Methods.First(m => m.Name == "BindCameraToLifecycle");
		{
			var il = bindCam.Body.GetILProcessor();
			var tryStart = bindCam.Body.ExceptionHandlers[0].TryStart;
			var leaveTarget = bindCam.Body.ExceptionHandlers[0].HandlerEnd; // IL_00e4: ret

			// Replace: ldarg.0; call View::get_Context(); castclass MainActivity
			// With:    call Platform::get_CurrentActivity(); castclass MainActivity
			var castMainAct = bindCam.Body.Instructions.First(i => i.OpCode == OpCodes.Castclass && i.Operand is TypeReference tr && tr.Name == "MainActivity");
			var callGetCtx = castMainAct.Previous;
			var ldarg0ForCtx = callGetCtx.Previous;
			il.Remove(ldarg0ForCtx);
			il.Replace(callGetCtx, il.Create(OpCodes.Call, getCurrentActivityMethod));

			// Check _disposed at start of try
			var firstOrigTry = tryStart;
			var iCheck = il.Create(OpCodes.Ldarg_0);
			il.InsertBefore(firstOrigTry, iCheck);
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Ldfld, fDisposed));
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Brfalse_S, firstOrigTry));
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Leave, leaveTarget));
			bindCam.Body.ExceptionHandlers[0].TryStart = iCheck;

			// Replace UseCase array construction (ldc.i4.3 -> check _isMiniMode: if mini use 2, else 3)
			var ldc3 = bindCam.Body.Instructions.First(i => i.OpCode == OpCodes.Ldc_I4_3);
			var callBind = bindCam.Body.Instructions.First(i => i.OpCode == OpCodes.Callvirt && i.Operand is MethodReference mr && mr.Name == "BindToLifecycle");
			// After ldc.i4.3 ... stelem.ref, before callvirt BindToLifecycle:
			// Easiest: before ldc.i4.3, branch to miniBind if _isMiniMode!
			var normalBindStart = ldc3;
			var miniBindInstr = il.Create(OpCodes.Ldc_I4_2);
			var afterBindStfld = callBind.Next; // stfld _camera

			var vUseCases = new VariableDefinition(useCaseArrayRef);
			bindCam.Body.Variables.Add(vUseCases);
			var storeUseCasesInstr = il.Create(OpCodes.Stloc, vUseCases);

			il.InsertBefore(normalBindStart, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(normalBindStart, il.Create(OpCodes.Ldfld, fIsMiniMode));
			il.InsertBefore(normalBindStart, il.Create(OpCodes.Brtrue_S, miniBindInstr));
			il.InsertBefore(callBind, il.Create(OpCodes.Br_S, storeUseCasesInstr));
			il.InsertBefore(callBind, miniBindInstr);
			il.InsertBefore(callBind, il.Create(OpCodes.Newarr, useCaseRef));
			il.InsertBefore(callBind, il.Create(OpCodes.Dup));
			il.InsertBefore(callBind, il.Create(OpCodes.Ldc_I4_0));
			il.InsertBefore(callBind, il.Create(OpCodes.Ldarg_3)); // preview
			il.InsertBefore(callBind, il.Create(OpCodes.Stelem_Ref));
			il.InsertBefore(callBind, il.Create(OpCodes.Dup));
			il.InsertBefore(callBind, il.Create(OpCodes.Ldc_I4_1));
			il.InsertBefore(callBind, il.Create(OpCodes.Ldarg_S, bindCam.Parameters[4])); // imageAnalyzer
			il.InsertBefore(callBind, il.Create(OpCodes.Stelem_Ref));
			il.InsertBefore(callBind, storeUseCasesInstr);
			il.InsertBefore(callBind, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(callBind, il.Create(OpCodes.Ldloc, vUseCases));
			il.InsertBefore(callBind, il.Create(OpCodes.Stfld, fBoundUseCases));
			il.InsertBefore(callBind, il.Create(OpCodes.Ldloc, vUseCases));

			// Also after SetLinearZoom(0.2f); pop; -> schedule ForceRelayout() (0ms, 150ms, 450ms), then if _isMiniMode: set _flashlight.Visibility = Gone (8) and leave!
			var setZoomPop = bindCam.Body.Instructions.First(i => i.OpCode == OpCodes.Callvirt && i.Operand is MethodReference mr && mr.Name == "SetLinearZoom").Next; // pop
			var afterPop = setZoomPop.Next;
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Leave, leaveTarget));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Callvirt, setVisibilityMethod));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldc_I4_8));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldfld, fFlashlight));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Brfalse_S, afterPop));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldfld, fIsMiniMode));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));

			// PostDelayed(new Runnable(ForceRelayout), 900L)
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Pop));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Callvirt, postDelayedMethod));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldc_I8, 900L));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Newobj, runnableCtor));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Newobj, actionCtor));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldftn, forceRelayoutMethod));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));

			// PostDelayed(new Runnable(ForceRelayout), 450L)
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Pop));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Callvirt, postDelayedMethod));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldc_I8, 450L));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Newobj, runnableCtor));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Newobj, actionCtor));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldftn, forceRelayoutMethod));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));

			// PostDelayed(new Runnable(ForceRelayout), 150L)
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Pop));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Callvirt, postDelayedMethod));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldc_I8, 150L));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Newobj, runnableCtor));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Newobj, actionCtor));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldftn, forceRelayoutMethod));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));

			// Post(new Runnable(ForceRelayout))
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Pop));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Callvirt, postMethod));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Newobj, runnableCtor));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Newobj, actionCtor));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldftn, forceRelayoutMethod));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));
		}

		// 6. Patch <>c__DisplayClass31_0::<BuildImageAnalyzer>b__0
		var dispClass = previewType.NestedTypes.First(t => t.Name == "<>c__DisplayClass31_0");
		var fThis = dispClass.Fields.First(f => f.Name == "<>4__this");
		var fCaptured = dispClass.Fields.First(f => f.Name == "barcodeWasCaptured");
		var lambda = dispClass.Methods.First(m => m.Name == "<BuildImageAnalyzer>b__0");
		{
			var shutdownMethod = lambda.Body.Instructions
				.Select(i => i.Operand as MethodReference)
				.First(mr => mr != null && mr.Name == "Shutdown");
			var linqFirstMethod = lambda.Body.Instructions
				.Select(i => i.Operand as MethodReference)
				.First(mr => mr != null && mr.Name == "First");
			var actionInvokeMethod = lambda.Body.Instructions
				.Select(i => i.Operand as MethodReference)
				.First(mr => mr != null && mr.Name == "Invoke");

			var il = lambda.Body.GetILProcessor();
			il.Body.Instructions.Clear();
			il.Body.Variables.Clear();
			il.Body.InitLocals = true;

			var vCode = new VariableDefinition(mod.TypeSystem.String);
			var vNow = new VariableDefinition(mod.TypeSystem.Int64);
			var vDt = new VariableDefinition(mod.ImportReference(dateTimeType));
			il.Body.Variables.Add(vCode);
			il.Body.Variables.Add(vNow);
			il.Body.Variables.Add(vDt);

			var lMini = il.Create(OpCodes.Ldarg_1);
			var lRet = il.Create(OpCodes.Ret);
			var lNotMiniInvoke = il.Create(OpCodes.Ldarg_0);
			var lCheckMiniInterval = il.Create(OpCodes.Ldloc_1);
			var lUpdateAndInvoke = il.Create(OpCodes.Ldarg_0);

			// if (<>4__this._disposed) return;
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fThis));
			il.Append(il.Create(OpCodes.Ldfld, fDisposed));
			il.Append(il.Create(OpCodes.Brtrue, lRet));

			// if (<>4__this._isMiniMode) goto lMini;
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fThis));
			il.Append(il.Create(OpCodes.Ldfld, fIsMiniMode));
			il.Append(il.Create(OpCodes.Brtrue, lMini));

			// Fullscreen path:
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fCaptured));
			il.Append(il.Create(OpCodes.Brtrue, lRet));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fThis));
			il.Append(il.Create(OpCodes.Ldfld, fCameraExecutor));
			il.Append(il.Create(OpCodes.Callvirt, shutdownMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldc_I4_1));
			il.Append(il.Create(OpCodes.Stfld, fCaptured));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fThis));
			il.Append(il.Create(OpCodes.Ldfld, fOnBarcodeScanned));
			il.Append(il.Create(OpCodes.Dup));
			il.Append(il.Create(OpCodes.Brfalse, lNotMiniInvoke));
			il.Append(il.Create(OpCodes.Ldarg_1));
			il.Append(il.Create(OpCodes.Call, linqFirstMethod));
			il.Append(il.Create(OpCodes.Callvirt, actionInvokeMethod));
			il.Append(il.Create(OpCodes.Ret));
			il.Append(lNotMiniInvoke); // pop null delegate
			il.Append(il.Create(OpCodes.Pop));
			il.Append(il.Create(OpCodes.Ret));

			// Mini path:
			// code = barcodes.First();
			il.Append(lMini);
			il.Append(il.Create(OpCodes.Call, linqFirstMethod));
			il.Append(il.Create(OpCodes.Stloc_0));

			// now = DateTime.UtcNow.Ticks / 10000L;
			il.Append(il.Create(OpCodes.Call, getUtcNowMethod));
			il.Append(il.Create(OpCodes.Stloc_2));
			il.Append(il.Create(OpCodes.Ldloca_S, vDt));
			il.Append(il.Create(OpCodes.Call, getTicksMethod));
			il.Append(il.Create(OpCodes.Ldc_I8, 10000L));
			il.Append(il.Create(OpCodes.Div));
			il.Append(il.Create(OpCodes.Stloc_1));

			// if (string.Equals(code, _lastMiniScanCode) && (now - _lastMiniScanTicks) < 1500L) return;
			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fThis));
			il.Append(il.Create(OpCodes.Ldfld, fLastMiniScanCode));
			il.Append(il.Create(OpCodes.Call, stringEqualsMethod));
			il.Append(il.Create(OpCodes.Brfalse_S, lCheckMiniInterval));

			il.Append(il.Create(OpCodes.Ldloc_1));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fThis));
			il.Append(il.Create(OpCodes.Ldfld, fLastMiniScanTicks));
			il.Append(il.Create(OpCodes.Sub));
			il.Append(il.Create(OpCodes.Ldc_I8, 1500L));
			il.Append(il.Create(OpCodes.Blt_S, lRet));

			// if ((now - _lastMiniScanTicks) < 350L) return;
			il.Append(lCheckMiniInterval);
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fThis));
			il.Append(il.Create(OpCodes.Ldfld, fLastMiniScanTicks));
			il.Append(il.Create(OpCodes.Sub));
			il.Append(il.Create(OpCodes.Ldc_I8, 350L));
			il.Append(il.Create(OpCodes.Blt_S, lRet));

			// _lastMiniScanCode = code; _lastMiniScanTicks = now;
			il.Append(lUpdateAndInvoke);
			il.Append(il.Create(OpCodes.Ldfld, fThis));
			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Stfld, fLastMiniScanCode));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fThis));
			il.Append(il.Create(OpCodes.Ldloc_1));
			il.Append(il.Create(OpCodes.Stfld, fLastMiniScanTicks));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fThis));
			il.Append(il.Create(OpCodes.Ldfld, fOnBarcodeScanned));
			il.Append(il.Create(OpCodes.Dup));
			var lPopNull = il.Create(OpCodes.Pop);
			il.Append(il.Create(OpCodes.Brfalse_S, lPopNull));
			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Callvirt, actionInvokeMethod));
			il.Append(il.Create(OpCodes.Ret));
			il.Append(lPopNull);
			il.Append(lRet);
		}

		// 7. Patch ActivityLifecycleObserver::OnStart: check _that._disposed
		var observerType = previewType.NestedTypes.First(t => t.Name == "ActivityLifecycleObserver");
		var fThat = observerType.Fields.First(f => f.Name == "_that");
		var onStartObs = observerType.Methods.First(m => m.Name == "OnStart");
		{
			var il = onStartObs.Body.GetILProcessor();
			var first = onStartObs.Body.Instructions.First();
			il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(first, il.Create(OpCodes.Ldfld, fThat));
			il.InsertBefore(first, il.Create(OpCodes.Ldfld, fDisposed));
			il.InsertBefore(first, il.Create(OpCodes.Brfalse_S, first));
			il.InsertBefore(first, il.Create(OpCodes.Ret));
		}

		// 8. Patch Dispose(bool): set _disposed = true, wrap camera torch/unbind/shutdown in try/catch, call _cameraProvider?.UnbindAll()
		var disposeMethod = previewType.Methods.First(m => m.Name == "Dispose");
		{
			var baseDispose = disposeMethod.Body.Instructions
				.Select(i => i.Operand as MethodReference)
				.First(mr => mr != null && mr.Name == "Dispose");
			var getCamInfo = disposeMethod.Body.Instructions
				.Select(i => i.Operand as MethodReference)
				.First(mr => mr != null && mr.Name == "get_CameraInfo");
			var getHasFlash = disposeMethod.Body.Instructions
				.Select(i => i.Operand as MethodReference)
				.First(mr => mr != null && mr.Name == "get_HasFlashUnit");
			var getCamControl = disposeMethod.Body.Instructions
				.Select(i => i.Operand as MethodReference)
				.First(mr => mr != null && mr.Name == "get_CameraControl");
			var enableTorch = disposeMethod.Body.Instructions
				.Select(i => i.Operand as MethodReference)
				.First(mr => mr != null && mr.Name == "EnableTorch");
			var shutdownMethod = disposeMethod.Body.Instructions
				.Select(i => i.Operand as MethodReference)
				.First(mr => mr != null && mr.Name == "Shutdown");

			var il = disposeMethod.Body.GetILProcessor();
			il.Body.Instructions.Clear();
			il.Body.ExceptionHandlers.Clear();
			il.Body.Variables.Clear();

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldc_I4_1));
			il.Append(il.Create(OpCodes.Stfld, fDisposed));

			// try { if (_camera != null && _camera.CameraInfo.HasFlashUnit) _camera.CameraControl.EnableTorch(false); } catch {}
			var try1Start = il.Create(OpCodes.Ldarg_0);
			var afterTry1 = il.Create(OpCodes.Ldarg_0);
			var lNoTorch = il.Create(OpCodes.Leave_S, afterTry1);
			var try1End = il.Create(OpCodes.Pop);

			il.Append(try1Start);
			il.Append(il.Create(OpCodes.Ldfld, fCamera));
			il.Append(il.Create(OpCodes.Brfalse_S, lNoTorch));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fCamera));
			il.Append(il.Create(OpCodes.Callvirt, getCamInfo));
			il.Append(il.Create(OpCodes.Callvirt, getHasFlash));
			il.Append(il.Create(OpCodes.Brfalse_S, lNoTorch));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fCamera));
			il.Append(il.Create(OpCodes.Callvirt, getCamControl));
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Callvirt, enableTorch));
			il.Append(il.Create(OpCodes.Pop));
			il.Append(lNoTorch);
			il.Append(try1End);
			il.Append(il.Create(OpCodes.Leave_S, afterTry1));
			il.Body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Catch)
			{
				CatchType = exceptionTypeRef,
				TryStart = try1Start,
				TryEnd = try1End,
				HandlerStart = try1End,
				HandlerEnd = afterTry1
			});

			// _camera = null;
			il.Append(afterTry1);
			il.Append(il.Create(OpCodes.Ldnull));
			il.Append(il.Create(OpCodes.Stfld, fCamera));

			// try { if (_cameraProvider != null && _boundUseCases != null) { _cameraProvider.Unbind(_boundUseCases); _boundUseCases = null; _cameraProvider = null; } } catch {}
			var try2Start = il.Create(OpCodes.Ldarg_0);
			var afterTry2 = il.Create(OpCodes.Ldarg_0);
			var lEndTry2 = il.Create(OpCodes.Leave_S, afterTry2);
			var try2End = il.Create(OpCodes.Pop);

			il.Append(try2Start);
			il.Append(il.Create(OpCodes.Ldfld, fCameraProvider));
			il.Append(il.Create(OpCodes.Brfalse_S, lEndTry2));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fBoundUseCases));
			il.Append(il.Create(OpCodes.Brfalse_S, lEndTry2));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fCameraProvider));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fBoundUseCases));
			il.Append(il.Create(OpCodes.Callvirt, unbindMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldnull));
			il.Append(il.Create(OpCodes.Stfld, fBoundUseCases));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldnull));
			il.Append(il.Create(OpCodes.Stfld, fCameraProvider));
			il.Append(lEndTry2);
			il.Append(try2End);
			il.Append(il.Create(OpCodes.Leave_S, afterTry2));
			il.Body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Catch)
			{
				CatchType = exceptionTypeRef,
				TryStart = try2Start,
				TryEnd = try2End,
				HandlerStart = try2End,
				HandlerEnd = afterTry2
			});

			// try { if (_cameraExecutor != null) _cameraExecutor.Shutdown(); } catch {}
			var try3Start = afterTry2;
			var afterTry3 = il.Create(OpCodes.Ldarg_0);
			var lEndTry3 = il.Create(OpCodes.Leave_S, afterTry3);
			var try3End = il.Create(OpCodes.Pop);

			il.Append(try3Start);
			il.Append(il.Create(OpCodes.Ldfld, fCameraExecutor));
			il.Append(il.Create(OpCodes.Brfalse_S, lEndTry3));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fCameraExecutor));
			il.Append(il.Create(OpCodes.Callvirt, shutdownMethod));
			il.Append(lEndTry3);
			il.Append(try3End);
			il.Append(il.Create(OpCodes.Leave_S, afterTry3));
			il.Body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Catch)
			{
				CatchType = exceptionTypeRef,
				TryStart = try3Start,
				TryEnd = try3End,
				HandlerStart = try3End,
				HandlerEnd = afterTry3
			});

			il.Append(afterTry3);
			il.Append(il.Create(OpCodes.Ldarg_1));
			il.Append(il.Create(OpCodes.Call, baseDispose));
			il.Append(il.Create(OpCodes.Ret));
		}

		asm.Write(outputDll);
		Console.WriteLine("Patched successfully: " + outputDll);
	}
}
