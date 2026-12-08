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
		var rendererType = mod.Types.First(t => t.FullName == "TransportMobileClient.Droid.Controls.QrCodeScanning.QrCodePreviewRenderer");
		var mainActivityType = mod.Types.First(t => t.FullName == "TransportMobileClient.Droid.MainActivity");

		// Resolve existing types/methods from existing references in module
		var processCameraProviderType = mod.GetTypeReferences().First(t => t.FullName == "AndroidX.Camera.Lifecycle.ProcessCameraProvider").Resolve();
		var imageViewType = mod.GetTypeReferences().First(t => t.FullName == "Android.Widget.ImageView").Resolve();
		var viewType = mod.GetTypeReferences().First(t => t.FullName == "Android.Views.View").Resolve();
		var useCaseType = mod.GetTypeReferences().First(t => t.FullName == "AndroidX.Camera.Core.UseCase").Resolve();
		var componentActivityType = mod.GetTypeReferences().First(t => t.FullName == "AndroidX.Core.App.ComponentActivity").Resolve();
		var lifecycleType = mod.GetTypeReferences().First(t => t.FullName == "AndroidX.Lifecycle.Lifecycle").Resolve();
		var lifecycleObserverType = mod.GetTypeReferences().First(t => t.FullName == "AndroidX.Lifecycle.ILifecycleObserver").Resolve();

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
		var removeCallbacksMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "RemoveCallbacks" && m.Parameters.Count == 1 && m.Parameters[0].ParameterType.Name == "IRunnable"));

		var measureSpecType = viewType.NestedTypes.First(t => t.Name == "MeasureSpec");
		var makeMeasureSpecMethod = mod.ImportReference(measureSpecType.Methods.First(m => m.Name == "MakeMeasureSpec" && m.Parameters.Count == 2));

		var monoAndroidMod = viewType.Module;
		var applicationType = monoAndroidMod.Types.First(t => t.FullName == "Android.App.Application");
		var getAppContextMethod = mod.ImportReference(applicationType.Methods.First(m => m.Name == "get_Context"));

		var viewGroupType = monoAndroidMod.Types.First(t => t.FullName == "Android.Views.ViewGroup");
		var addChildViewAddedMethod = mod.ImportReference(viewGroupType.Methods.First(m => m.Name == "add_ChildViewAdded"));
		var removeChildViewAddedMethod = mod.ImportReference(viewGroupType.Methods.First(m => m.Name == "remove_ChildViewAdded"));
		var childViewAddedArgsType = viewGroupType.NestedTypes.First(t => t.Name == "ChildViewAddedEventArgs");
		var childViewAddedArgsRef = mod.ImportReference(childViewAddedArgsType);

		var executorServiceType = monoAndroidMod.Types.First(t => t.FullName == "Java.Util.Concurrent.IExecutorService");
		var getIsShutdownMethod = mod.ImportReference(executorServiceType.Methods.First(m => m.Name == "get_IsShutdown"));

		var eventHandlerOpenType = mscorlibMod.Types.First(t => t.FullName == "System.EventHandler`1");
		var eventHandlerClosedType = new GenericInstanceType(mod.ImportReference(eventHandlerOpenType));
		eventHandlerClosedType.GenericArguments.Add(childViewAddedArgsRef);
		var eventHandlerCtor = new MethodReference(".ctor", mod.TypeSystem.Void, eventHandlerClosedType)
		{
			HasThis = true,
			Parameters = { new ParameterDefinition(mod.TypeSystem.Object), new ParameterDefinition(mod.TypeSystem.IntPtr) }
		};
		var eventHandlerTypeRef = eventHandlerClosedType;

		var actionType = mscorlibMod.Types.First(t => t.FullName == "System.Action");
		var actionCtor = mod.ImportReference(actionType.Methods.First(m => m.IsConstructor && m.Parameters.Count == 2));
		var runnableType = monoAndroidMod.Types.First(t => t.FullName == "Java.Lang.Runnable");
		var runnableRef = mod.ImportReference(runnableType);
		var runnableCtor = mod.ImportReference(runnableType.Methods.First(m => m.IsConstructor && m.Parameters.Count == 1 && m.Parameters[0].ParameterType.FullName == "System.Action"));

		var unbindMethod = mod.ImportReference(processCameraProviderType.Methods.First(m => m.Name == "Unbind" && m.Parameters.Count == 1));
		var useCaseRef = mod.ImportReference(useCaseType);
		var useCaseArrayRef = new ArrayType(useCaseRef);

		var getComponentActivityLifecycleMethod = mod.ImportReference(componentActivityType.Methods.First(m => m.Name == "get_Lifecycle"));
		var removeObserverMethod = mod.ImportReference(lifecycleType.Methods.First(m => m.Name == "RemoveObserver"));
		var addObserverMethod = mod.ImportReference(lifecycleType.Methods.First(m => m.Name == "AddObserver"));
		var lifecycleObserverRef = mod.ImportReference(lifecycleObserverType);
		var componentActivityRef = mod.ImportReference(componentActivityType);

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
		var fIsPaused = new FieldDefinition("_isPaused", FieldAttributes.Private, mod.TypeSystem.Boolean);
		var fDisposed = new FieldDefinition("_disposed", FieldAttributes.Private, mod.TypeSystem.Boolean);
		var fCameraProvider = new FieldDefinition("_cameraProvider", FieldAttributes.Private, mod.ImportReference(processCameraProviderType));
		var fBoundUseCases = new FieldDefinition("_boundUseCases", FieldAttributes.Private, useCaseArrayRef);
		var fQrFrame = new FieldDefinition("_qrFrame", FieldAttributes.Private, mod.ImportReference(imageViewType));
		var fLastMiniScanTicks = new FieldDefinition("_lastMiniScanTicks", FieldAttributes.Private, mod.TypeSystem.Int64);
		var fLastMiniScanCode = new FieldDefinition("_lastMiniScanCode", FieldAttributes.Private, mod.TypeSystem.String);
		var fRelayoutRunnable = new FieldDefinition("_relayoutRunnable", FieldAttributes.Private, runnableRef);
		var fChildAddedHandler = new FieldDefinition("_childAddedHandler", FieldAttributes.Private, eventHandlerTypeRef);
		var fLifecycleObserver = new FieldDefinition("_lifecycleObserver", FieldAttributes.Private, lifecycleObserverRef);

		previewType.Fields.Add(fIsMiniMode);
		previewType.Fields.Add(fIsPaused);
		previewType.Fields.Add(fDisposed);
		previewType.Fields.Add(fCameraProvider);
		previewType.Fields.Add(fBoundUseCases);
		previewType.Fields.Add(fQrFrame);
		previewType.Fields.Add(fLastMiniScanTicks);
		previewType.Fields.Add(fLastMiniScanCode);
		previewType.Fields.Add(fRelayoutRunnable);
		previewType.Fields.Add(fChildAddedHandler);
		previewType.Fields.Add(fLifecycleObserver);

		var startCameraScanningMethod = previewType.Methods.First(m => m.Name == "StartCameraScanning");

		// Add helper method ForceRelayout()
		var forceRelayoutMethod = new MethodDefinition("ForceRelayout", MethodAttributes.Private | MethodAttributes.HideBySig, mod.TypeSystem.Void);
		{
			forceRelayoutMethod.Body.InitLocals = true;
			forceRelayoutMethod.Body.Variables.Add(new VariableDefinition(mod.TypeSystem.Int32));
			forceRelayoutMethod.Body.Variables.Add(new VariableDefinition(mod.TypeSystem.Int32));
			var il = forceRelayoutMethod.Body.GetILProcessor();
			var lRet = il.Create(OpCodes.Ret);

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fDisposed));
			il.Append(il.Create(OpCodes.Brtrue_S, lRet));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Callvirt, getWidthMethod));
			il.Append(il.Create(OpCodes.Stloc_0));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Callvirt, getHeightMethod));
			il.Append(il.Create(OpCodes.Stloc_1));

			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Ble_S, lRet));
			il.Append(il.Create(OpCodes.Ldloc_1));
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Ble_S, lRet));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Ldc_I4, 0x40000000));
			il.Append(il.Create(OpCodes.Call, makeMeasureSpecMethod));
			il.Append(il.Create(OpCodes.Ldloc_1));
			il.Append(il.Create(OpCodes.Ldc_I4, 0x40000000));
			il.Append(il.Create(OpCodes.Call, makeMeasureSpecMethod));
			il.Append(il.Create(OpCodes.Callvirt, measureMethod));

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
			il.Append(il.Create(OpCodes.Ldfld, fRelayoutRunnable));
			il.Append(il.Create(OpCodes.Brfalse_S, lRet));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fRelayoutRunnable));
			il.Append(il.Create(OpCodes.Callvirt, postMethod));
			il.Append(il.Create(OpCodes.Pop));
			il.Append(lRet);
		}
		previewType.Methods.Add(onPreviewChildAddedMethod);

		// Add PauseMini() -> sets _isPaused = true, removes relayout callbacks, unbinds _boundUseCases without destroying View
		var pauseMiniMethod = new MethodDefinition("PauseMini", MethodAttributes.Private | MethodAttributes.HideBySig, mod.TypeSystem.Void);
		{
			var il = pauseMiniMethod.Body.GetILProcessor();
			var skipRemoveCb = il.Create(OpCodes.Ldarg_0);
			var tryStart = il.Create(OpCodes.Ldarg_0);
			var afterTry = il.Create(OpCodes.Ret);
			var lEndTry = il.Create(OpCodes.Leave_S, afterTry);
			var tryEnd = il.Create(OpCodes.Pop);

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldc_I4_1));
			il.Append(il.Create(OpCodes.Stfld, fIsPaused));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fRelayoutRunnable));
			il.Append(il.Create(OpCodes.Brfalse_S, skipRemoveCb));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fRelayoutRunnable));
			il.Append(il.Create(OpCodes.Callvirt, removeCallbacksMethod));
			il.Append(il.Create(OpCodes.Pop));

			il.Append(skipRemoveCb);
			il.Append(il.Create(OpCodes.Ldnull));
			il.Append(il.Create(OpCodes.Stfld, fCamera));

			il.Append(tryStart);
			il.Append(il.Create(OpCodes.Ldfld, fCameraProvider));
			il.Append(il.Create(OpCodes.Brfalse_S, lEndTry));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fBoundUseCases));
			il.Append(il.Create(OpCodes.Brfalse_S, lEndTry));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fCameraProvider));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fBoundUseCases));
			il.Append(il.Create(OpCodes.Callvirt, unbindMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldnull));
			il.Append(il.Create(OpCodes.Stfld, fBoundUseCases));
			il.Append(lEndTry);
			il.Append(tryEnd);
			il.Append(il.Create(OpCodes.Leave_S, afterTry));

			pauseMiniMethod.Body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Catch)
			{
				CatchType = exceptionTypeRef,
				TryStart = tryStart,
				TryEnd = tryEnd,
				HandlerStart = tryEnd,
				HandlerEnd = afterTry
			});

			il.Append(afterTry);
		}
		previewType.Methods.Add(pauseMiniMethod);

		// Add Watchdog(): while mini camera is resumed but not bound (_camera == null), retry StartCameraScanning every 1s
		var watchdogMethod = new MethodDefinition("Watchdog", MethodAttributes.Private | MethodAttributes.HideBySig, mod.TypeSystem.Void);
		{
			var il = watchdogMethod.Body.GetILProcessor();
			var lRet = il.Create(OpCodes.Ret);
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fDisposed));
			il.Append(il.Create(OpCodes.Brtrue_S, lRet));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fIsPaused));
			il.Append(il.Create(OpCodes.Brtrue_S, lRet));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fCamera));
			il.Append(il.Create(OpCodes.Brtrue_S, lRet));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Call, startCameraScanningMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldftn, watchdogMethod));
			il.Append(il.Create(OpCodes.Newobj, actionCtor));
			il.Append(il.Create(OpCodes.Newobj, runnableCtor));
			il.Append(il.Create(OpCodes.Ldc_I8, 1000L));
			il.Append(il.Create(OpCodes.Callvirt, postDelayedMethod));
			il.Append(il.Create(OpCodes.Pop));
			il.Append(lRet);
		}
		previewType.Methods.Add(watchdogMethod);

		// Add ResumeMini() -> if (!_disposed && _isPaused) { _isPaused = false; StartCameraScanning(); }
		var resumeMiniMethod = new MethodDefinition("ResumeMini", MethodAttributes.Private | MethodAttributes.HideBySig, mod.TypeSystem.Void);
		{
			var il = resumeMiniMethod.Body.GetILProcessor();
			var lRet = il.Create(OpCodes.Ret);
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fDisposed));
			il.Append(il.Create(OpCodes.Brtrue_S, lRet));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fIsPaused));
			il.Append(il.Create(OpCodes.Brfalse_S, lRet));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Stfld, fIsPaused));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Call, startCameraScanningMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldftn, watchdogMethod));
			il.Append(il.Create(OpCodes.Newobj, actionCtor));
			il.Append(il.Create(OpCodes.Newobj, runnableCtor));
			il.Append(il.Create(OpCodes.Ldc_I8, 1500L));
			il.Append(il.Create(OpCodes.Callvirt, postDelayedMethod));
			il.Append(il.Create(OpCodes.Pop));
			il.Append(lRet);
		}
		previewType.Methods.Add(resumeMiniMethod);

		// 1. Patch BindControls: find _qrFrame, create _relayoutRunnable & _childAddedHandler, attach ChildViewAdded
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

			// _relayoutRunnable = new Runnable(ForceRelayout);
			il.InsertBefore(ret, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ret, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ret, il.Create(OpCodes.Ldftn, forceRelayoutMethod));
			il.InsertBefore(ret, il.Create(OpCodes.Newobj, actionCtor));
			il.InsertBefore(ret, il.Create(OpCodes.Newobj, runnableCtor));
			il.InsertBefore(ret, il.Create(OpCodes.Stfld, fRelayoutRunnable));

			// _childAddedHandler = new EventHandler<ChildViewAddedEventArgs>(OnPreviewChildAdded);
			il.InsertBefore(ret, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ret, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ret, il.Create(OpCodes.Ldftn, onPreviewChildAddedMethod));
			il.InsertBefore(ret, il.Create(OpCodes.Newobj, eventHandlerCtor));
			il.InsertBefore(ret, il.Create(OpCodes.Stfld, fChildAddedHandler));

			// _previewView.ChildViewAdded += _childAddedHandler;
			il.InsertBefore(ret, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ret, il.Create(OpCodes.Ldfld, fPreviewView));
			il.InsertBefore(ret, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ret, il.Create(OpCodes.Ldfld, fChildAddedHandler));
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

		// 3. Patch set_BottomText: in _isMiniMode, handle "__MINI_PAUSE__" and "__MINI_RESUME__" and return
		var setBottomText = previewType.Methods.First(m => m.Name == "set_BottomText");
		{
			var origSetText = setBottomText.Body.Instructions
				.Select(i => i.Operand as MethodReference)
				.First(mr => mr != null && mr.Name == "set_Text");
			var il = setBottomText.Body.GetILProcessor();
			il.Body.Instructions.Clear();
			il.Body.ExceptionHandlers.Clear();
			il.Body.Variables.Clear();

			var lNormal = il.Create(OpCodes.Ldarg_0);
			var lCheckResume = il.Create(OpCodes.Ldarg_1);
			var lRet = il.Create(OpCodes.Ret);

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fIsMiniMode));
			il.Append(il.Create(OpCodes.Brfalse_S, lNormal));

			il.Append(il.Create(OpCodes.Ldarg_1));
			il.Append(il.Create(OpCodes.Ldstr, "__MINI_PAUSE__"));
			il.Append(il.Create(OpCodes.Call, stringOpEqMethod));
			il.Append(il.Create(OpCodes.Brfalse_S, lCheckResume));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Call, pauseMiniMethod));
			il.Append(il.Create(OpCodes.Ret));

			il.Append(lCheckResume);
			il.Append(il.Create(OpCodes.Ldstr, "__MINI_RESUME__"));
			il.Append(il.Create(OpCodes.Call, stringOpEqMethod));
			il.Append(il.Create(OpCodes.Brfalse_S, lRet));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Call, resumeMiniMethod));
			il.Append(lRet);

			il.Append(lNormal);
			il.Append(il.Create(OpCodes.Ldfld, fBottomText));
			il.Append(il.Create(OpCodes.Ldarg_1));
			il.Append(il.Create(OpCodes.Callvirt, origSetText));
			il.Append(il.Create(OpCodes.Ret));
		}

		// 3b. Patch StartCameraScanning: reuse _cameraExecutor if already alive
		{
			var il = startCameraScanningMethod.Body.GetILProcessor();
			var newExecCall = startCameraScanningMethod.Body.Instructions
				.First(i => i.Operand is MethodReference mr && mr.Name == "NewSingleThreadExecutor");
			var ldargBeforeExec = newExecCall.Previous;
			var stfldExec = newExecCall.Next;
			var afterStfld = stfldExec.Next;

			il.InsertBefore(ldargBeforeExec, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ldargBeforeExec, il.Create(OpCodes.Ldfld, fCameraExecutor));
			il.InsertBefore(ldargBeforeExec, il.Create(OpCodes.Brfalse_S, ldargBeforeExec));
			il.InsertBefore(ldargBeforeExec, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ldargBeforeExec, il.Create(OpCodes.Ldfld, fCameraExecutor));
			il.InsertBefore(ldargBeforeExec, il.Create(OpCodes.Callvirt, getIsShutdownMethod));
			il.InsertBefore(ldargBeforeExec, il.Create(OpCodes.Brfalse_S, afterStfld));
		}

		// 4. Patch OnStartCameraScanning: check _disposed || _isPaused and store _cameraProvider
		var onStartScanning = previewType.Methods.First(m => m.Name == "OnStartCameraScanning");
		{
			var il = onStartScanning.Body.GetILProcessor();
			var first = onStartScanning.Body.Instructions.First();
			il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(first, il.Create(OpCodes.Ldfld, fDisposed));
			il.InsertBefore(first, il.Create(OpCodes.Brtrue_S, first));
			var lCheckPaused = il.Create(OpCodes.Ldarg_0);
			var lRet = il.Create(OpCodes.Ret);
			// Fix branch: let's insert clean guard instructions before first:
			// Actually rebuild the 2 checks cleanly before first
			var instrs = onStartScanning.Body.Instructions;
			il.Remove(instrs[0]);
			il.Remove(instrs[0]);
			il.Remove(instrs[0]);

			il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(first, il.Create(OpCodes.Ldfld, fDisposed));
			il.InsertBefore(first, il.Create(OpCodes.Brfalse_S, lCheckPaused));
			il.InsertBefore(first, il.Create(OpCodes.Ret));
			il.InsertBefore(first, lCheckPaused);
			il.InsertBefore(first, il.Create(OpCodes.Ldfld, fIsPaused));
			il.InsertBefore(first, il.Create(OpCodes.Brfalse_S, first));
			il.InsertBefore(first, lRet);

			// Find stloc.1 (stores ProcessCameraProvider)
			var stloc1 = onStartScanning.Body.Instructions.First(i => i.OpCode == OpCodes.Stloc_1);
			il.InsertAfter(stloc1, il.Create(OpCodes.Stfld, fCameraProvider));
			il.InsertAfter(stloc1, il.Create(OpCodes.Ldloc_1));
			il.InsertAfter(stloc1, il.Create(OpCodes.Ldarg_0));

			// Wrap whole body in try { ... } catch (Exception) { } so camera provider failures never crash the app
			{
				var body = onStartScanning.Body;
				var ins = body.Instructions;
				var retI = ins.Last();
				if (retI.OpCode != OpCodes.Ret) throw new Exception("OnStartCameraScanning: last instruction is not ret");
				var leaveI = il.Create(OpCodes.Leave, retI);
				var popI = il.Create(OpCodes.Pop);
				var leave2 = il.Create(OpCodes.Leave, retI);
				il.InsertBefore(retI, leaveI);
				il.InsertBefore(retI, popI);
				il.InsertBefore(retI, leave2);
				foreach (var ii in ins)
				{
					if (ii == leaveI || ii == leave2 || ii == retI) continue;
					if (ii.OpCode == OpCodes.Ret) { ii.OpCode = OpCodes.Leave; ii.Operand = retI; }
					else if (ii.Operand == retI) { ii.Operand = leaveI; }
				}
				body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Catch)
				{
					CatchType = exceptionTypeRef,
					TryStart = ins.First(),
					TryEnd = popI,
					HandlerStart = popI,
					HandlerEnd = retI
				});
			}
		}

		// 5. Patch BindCameraToLifecycle: check _disposed || _isPaused, safe Platform.CurrentActivity is MainActivity, 2 use cases in mini mode, relayout scheduling, _lifecycleObserver tracking, Application.Context Toast guarded by !_disposed
		var bindCam = previewType.Methods.First(m => m.Name == "BindCameraToLifecycle");
		{
			var il = bindCam.Body.GetILProcessor();
			var tryStart = bindCam.Body.ExceptionHandlers[0].TryStart;
			var leaveTarget = bindCam.Body.ExceptionHandlers[0].HandlerEnd;

			// Replace: ldarg.0; call View::get_Context(); castclass MainActivity
			// With:    call Platform::get_CurrentActivity(); isinst MainActivity; dup; brtrue ok; pop; leave leaveTarget
			var castMainAct = bindCam.Body.Instructions.First(i => i.OpCode == OpCodes.Castclass && i.Operand is TypeReference tr && tr.Name == "MainActivity");
			var callGetCtx = castMainAct.Previous;
			var ldarg0ForCtx = callGetCtx.Previous;
			var stloc0AfterCast = castMainAct.Next;
			il.Remove(ldarg0ForCtx);
			il.Replace(callGetCtx, il.Create(OpCodes.Call, getCurrentActivityMethod));
			var isInstMain = il.Create(OpCodes.Isinst, mainActivityType);
			il.Replace(castMainAct, isInstMain);
			il.InsertBefore(stloc0AfterCast, il.Create(OpCodes.Dup));
			il.InsertBefore(stloc0AfterCast, il.Create(OpCodes.Brtrue_S, stloc0AfterCast));
			il.InsertBefore(stloc0AfterCast, il.Create(OpCodes.Pop));
			il.InsertBefore(stloc0AfterCast, il.Create(OpCodes.Leave, leaveTarget));

			// Check _disposed || _isPaused at start of try
			var firstOrigTry = tryStart;
			var iCheckDisp = il.Create(OpCodes.Ldarg_0);
			var iCheckPaused = il.Create(OpCodes.Ldarg_0);
			var iRetNull1 = il.Create(OpCodes.Leave, leaveTarget);
			var iRetNull2 = il.Create(OpCodes.Leave, leaveTarget);
			il.InsertBefore(firstOrigTry, iCheckDisp);
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Ldfld, fDisposed));
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Brfalse_S, iCheckPaused));
			il.InsertBefore(firstOrigTry, iRetNull1);
			il.InsertBefore(firstOrigTry, iCheckPaused);
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Ldfld, fIsPaused));
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Brfalse_S, firstOrigTry));
			il.InsertBefore(firstOrigTry, iRetNull2);
			bindCam.Body.ExceptionHandlers[0].TryStart = iCheckDisp;

			// UseCase array construction
			var ldc3 = bindCam.Body.Instructions.First(i => i.OpCode == OpCodes.Ldc_I4_3);
			var callBind = bindCam.Body.Instructions.First(i => i.OpCode == OpCodes.Callvirt && i.Operand is MethodReference mr && mr.Name == "BindToLifecycle");
			var normalBindStart = ldc3;
			var miniBindInstr = il.Create(OpCodes.Ldc_I4_2);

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
			il.InsertBefore(callBind, il.Create(OpCodes.Ldarg_3));
			il.InsertBefore(callBind, il.Create(OpCodes.Stelem_Ref));
			il.InsertBefore(callBind, il.Create(OpCodes.Dup));
			il.InsertBefore(callBind, il.Create(OpCodes.Ldc_I4_1));
			il.InsertBefore(callBind, il.Create(OpCodes.Ldarg_S, bindCam.Parameters[4]));
			il.InsertBefore(callBind, il.Create(OpCodes.Stelem_Ref));
			il.InsertBefore(callBind, storeUseCasesInstr);
			il.InsertBefore(callBind, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(callBind, il.Create(OpCodes.Ldloc, vUseCases));
			il.InsertBefore(callBind, il.Create(OpCodes.Stfld, fBoundUseCases));
			il.InsertBefore(callBind, il.Create(OpCodes.Ldloc, vUseCases));

			// Schedule ForceRelayout via cached _relayoutRunnable (0, 150ms, 450ms), then if _isMiniMode: hide _flashlight and leave
			var setZoomPop = bindCam.Body.Instructions.First(i => i.OpCode == OpCodes.Callvirt && i.Operand is MethodReference mr && mr.Name == "SetLinearZoom").Next;
			var afterPop = setZoomPop.Next;
			var lSkipRelayout = il.Create(OpCodes.Ldarg_0);

			// Reverse order InsertAfter(setZoomPop, ...):
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Leave, leaveTarget));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Callvirt, setVisibilityMethod));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldc_I4_8));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldfld, fFlashlight));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Brfalse_S, afterPop));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldfld, fIsMiniMode));
			il.InsertAfter(setZoomPop, lSkipRelayout);

			il.InsertAfter(setZoomPop, il.Create(OpCodes.Pop));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Callvirt, postDelayedMethod));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldc_I8, 450L));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldfld, fRelayoutRunnable));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));

			il.InsertAfter(setZoomPop, il.Create(OpCodes.Pop));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Callvirt, postDelayedMethod));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldc_I8, 150L));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldfld, fRelayoutRunnable));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));

			il.InsertAfter(setZoomPop, il.Create(OpCodes.Pop));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Callvirt, postMethod));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldfld, fRelayoutRunnable));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));

			il.InsertAfter(setZoomPop, il.Create(OpCodes.Brfalse_S, lSkipRelayout));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldfld, fRelayoutRunnable));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));

			// Track _lifecycleObserver so Dispose can RemoveObserver (RES-1)
			var addObsCall = bindCam.Body.Instructions.First(i => i.OpCode == OpCodes.Callvirt && i.Operand is MethodReference mr && mr.Name == "AddObserver");
			var newObsInstr = addObsCall.Previous;
			var ldargForObs = newObsInstr.Previous;
			var getLifecyleCall = ldargForObs.Previous;
			var ldloc0ForLifecycle = getLifecyleCall.Previous;

			var vObs = new VariableDefinition(lifecycleObserverRef);
			bindCam.Body.Variables.Add(vObs);
			il.InsertBefore(ldloc0ForLifecycle, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ldloc0ForLifecycle, il.Create(OpCodes.Ldfld, fLifecycleObserver));
			il.InsertBefore(ldloc0ForLifecycle, il.Create(OpCodes.Brfalse_S, ldloc0ForLifecycle));
			il.InsertBefore(ldloc0ForLifecycle, il.Create(OpCodes.Ldloc_0));
			il.InsertBefore(ldloc0ForLifecycle, il.Create(OpCodes.Callvirt, getLifecyleCall.Operand as MethodReference));
			il.InsertBefore(ldloc0ForLifecycle, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ldloc0ForLifecycle, il.Create(OpCodes.Ldfld, fLifecycleObserver));
			il.InsertBefore(ldloc0ForLifecycle, il.Create(OpCodes.Callvirt, removeObserverMethod));

			il.InsertBefore(addObsCall, il.Create(OpCodes.Stloc, vObs));
			il.InsertBefore(addObsCall, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(addObsCall, il.Create(OpCodes.Ldloc, vObs));
			il.InsertBefore(addObsCall, il.Create(OpCodes.Stfld, fLifecycleObserver));
			il.InsertBefore(addObsCall, il.Create(OpCodes.Ldloc, vObs));

			// Guard catch block Toast with !_disposed and use Application.Context (ERR-3)
			var toastCall = bindCam.Body.Instructions.First(i => i.Operand is MethodReference mr && mr.Name == "MakeText");
			var ldargBeforeToast = bindCam.Body.Instructions.First(i => i.Offset >= bindCam.Body.ExceptionHandlers[0].HandlerStart.Offset && i.OpCode == OpCodes.Ldarg_0 && i.Next != null && i.Next.Operand is MethodReference mr && mr.Name == "get_Context");
			var callCtxInToast = ldargBeforeToast.Next;
			il.Remove(ldargBeforeToast);
			var newCallAppCtx = il.Create(OpCodes.Call, getAppContextMethod);
			il.Replace(callCtxInToast, newCallAppCtx);
			il.InsertBefore(newCallAppCtx, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(newCallAppCtx, il.Create(OpCodes.Ldfld, fDisposed));
			il.InsertBefore(newCallAppCtx, il.Create(OpCodes.Brfalse_S, newCallAppCtx));
			il.InsertBefore(newCallAppCtx, il.Create(OpCodes.Leave, leaveTarget));
		}

		// 6. Patch <>c__DisplayClass31_0::<BuildImageAnalyzer>b__0 (check _disposed || _isPaused)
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

			// if (<>4__this._disposed || <>4__this._isPaused) return;
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fThis));
			il.Append(il.Create(OpCodes.Ldfld, fDisposed));
			il.Append(il.Create(OpCodes.Brtrue, lRet));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fThis));
			il.Append(il.Create(OpCodes.Ldfld, fIsPaused));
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
			il.Append(lNotMiniInvoke);
			il.Append(il.Create(OpCodes.Pop));
			il.Append(il.Create(OpCodes.Ret));

			// Mini path:
			il.Append(lMini);
			il.Append(il.Create(OpCodes.Call, linqFirstMethod));
			il.Append(il.Create(OpCodes.Stloc_0));

			il.Append(il.Create(OpCodes.Call, getUtcNowMethod));
			il.Append(il.Create(OpCodes.Stloc_2));
			il.Append(il.Create(OpCodes.Ldloca_S, vDt));
			il.Append(il.Create(OpCodes.Call, getTicksMethod));
			il.Append(il.Create(OpCodes.Ldc_I8, 10000L));
			il.Append(il.Create(OpCodes.Div));
			il.Append(il.Create(OpCodes.Stloc_1));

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

			il.Append(lCheckMiniInterval);
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fThis));
			il.Append(il.Create(OpCodes.Ldfld, fLastMiniScanTicks));
			il.Append(il.Create(OpCodes.Sub));
			il.Append(il.Create(OpCodes.Ldc_I8, 350L));
			il.Append(il.Create(OpCodes.Blt_S, lRet));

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

		// 8. Patch Dispose(bool): _disposed=true, _isPaused=true, unhook ChildViewAdded, RemoveCallbacks, RemoveObserver, torch off, Unbind, Shutdown executor & null, base.Dispose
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
			il.Body.InitLocals = true;
			var vCompAct = new VariableDefinition(componentActivityRef);
			il.Body.Variables.Add(vCompAct);

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldc_I4_1));
			il.Append(il.Create(OpCodes.Stfld, fDisposed));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldc_I4_1));
			il.Append(il.Create(OpCodes.Stfld, fIsPaused));

			// try { if (_previewView != null && _childAddedHandler != null) { _previewView.ChildViewAdded -= _childAddedHandler; _childAddedHandler = null; } } catch {}
			var tryChildStart = il.Create(OpCodes.Ldarg_0);
			var afterTryChild = il.Create(OpCodes.Ldarg_0);
			var lEndTryChild = il.Create(OpCodes.Leave_S, afterTryChild);
			var tryChildCatch = il.Create(OpCodes.Pop);
			il.Append(tryChildStart);
			il.Append(il.Create(OpCodes.Ldfld, fPreviewView));
			il.Append(il.Create(OpCodes.Brfalse_S, lEndTryChild));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fChildAddedHandler));
			il.Append(il.Create(OpCodes.Brfalse_S, lEndTryChild));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fPreviewView));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fChildAddedHandler));
			il.Append(il.Create(OpCodes.Callvirt, removeChildViewAddedMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldnull));
			il.Append(il.Create(OpCodes.Stfld, fChildAddedHandler));
			il.Append(lEndTryChild);
			il.Append(tryChildCatch);
			il.Append(il.Create(OpCodes.Leave_S, afterTryChild));
			il.Body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Catch)
			{
				CatchType = exceptionTypeRef,
				TryStart = tryChildStart,
				TryEnd = tryChildCatch,
				HandlerStart = tryChildCatch,
				HandlerEnd = afterTryChild
			});

			// try { if (_relayoutRunnable != null) { RemoveCallbacks(_relayoutRunnable); _relayoutRunnable = null; } } catch {}
			var tryCbStart = afterTryChild;
			var afterTryCb = il.Create(OpCodes.Ldarg_0);
			var lEndTryCb = il.Create(OpCodes.Leave_S, afterTryCb);
			var tryCbCatch = il.Create(OpCodes.Pop);
			il.Append(tryCbStart);
			il.Append(il.Create(OpCodes.Ldfld, fRelayoutRunnable));
			il.Append(il.Create(OpCodes.Brfalse_S, lEndTryCb));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fRelayoutRunnable));
			il.Append(il.Create(OpCodes.Callvirt, removeCallbacksMethod));
			il.Append(il.Create(OpCodes.Pop));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldnull));
			il.Append(il.Create(OpCodes.Stfld, fRelayoutRunnable));
			il.Append(lEndTryCb);
			il.Append(tryCbCatch);
			il.Append(il.Create(OpCodes.Leave_S, afterTryCb));
			il.Body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Catch)
			{
				CatchType = exceptionTypeRef,
				TryStart = tryCbStart,
				TryEnd = tryCbCatch,
				HandlerStart = tryCbCatch,
				HandlerEnd = afterTryCb
			});

			// try { if (_lifecycleObserver != null) { var act = Platform.CurrentActivity as ComponentActivity; if (act != null) act.Lifecycle.RemoveObserver(_lifecycleObserver); _lifecycleObserver = null; } } catch {}
			var tryObsStart = afterTryCb;
			var afterTryObs = il.Create(OpCodes.Ldarg_0);
			var lClearObsNull = il.Create(OpCodes.Ldarg_0);
			var lEndTryObs = il.Create(OpCodes.Leave_S, afterTryObs);
			var tryObsCatch = il.Create(OpCodes.Pop);
			il.Append(tryObsStart);
			il.Append(il.Create(OpCodes.Ldfld, fLifecycleObserver));
			il.Append(il.Create(OpCodes.Brfalse_S, lEndTryObs));
			il.Append(il.Create(OpCodes.Call, getCurrentActivityMethod));
			il.Append(il.Create(OpCodes.Isinst, componentActivityRef));
			il.Append(il.Create(OpCodes.Stloc_0));
			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Brfalse_S, lClearObsNull));
			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Callvirt, getComponentActivityLifecycleMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fLifecycleObserver));
			il.Append(il.Create(OpCodes.Callvirt, removeObserverMethod));
			il.Append(lClearObsNull);
			il.Append(il.Create(OpCodes.Ldnull));
			il.Append(il.Create(OpCodes.Stfld, fLifecycleObserver));
			il.Append(lEndTryObs);
			il.Append(tryObsCatch);
			il.Append(il.Create(OpCodes.Leave_S, afterTryObs));
			il.Body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Catch)
			{
				CatchType = exceptionTypeRef,
				TryStart = tryObsStart,
				TryEnd = tryObsCatch,
				HandlerStart = tryObsCatch,
				HandlerEnd = afterTryObs
			});

			// try { if (_camera != null && _camera.CameraInfo.HasFlashUnit) _camera.CameraControl.EnableTorch(false); } catch {}
			var try1Start = afterTryObs;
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

			// try { if (_cameraExecutor != null) { _cameraExecutor.Shutdown(); _cameraExecutor = null; } } catch {}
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
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldnull));
			il.Append(il.Create(OpCodes.Stfld, fCameraExecutor));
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

		// 9. Patch QrCodePreviewRenderer: override OnElementPropertyChanged to forward TopText and BottomText changes dynamically
		{
			var xfPlatformAsm = resolver.Resolve(AssemblyNameReference.Parse("Xamarin.Forms.Platform.Android"));
			var viewRendererGeneric = xfPlatformAsm.MainModule.Types.First(t => t.FullName == "Xamarin.Forms.Platform.Android.ViewRenderer`2");
			var coreAsm = resolver.Resolve(AssemblyNameReference.Parse("TransportMobileClient"));
			var xfQrPreviewTypeRef = mod.ImportReference(coreAsm.MainModule.Types.First(t => t.FullName == "TransportMobileClient.Views.QrCodePreview"));
			var previewTypeRef = previewType;

			var systemAsm = resolver.Resolve(AssemblyNameReference.Parse("System"));
			var propChangedArgsType = systemAsm.MainModule.Types.First(t => t.FullName == "System.ComponentModel.PropertyChangedEventArgs");
			var propChangedArgsRef = mod.ImportReference(propChangedArgsType);
			var getPropertyNameMethod = mod.ImportReference(propChangedArgsType.Methods.First(m => m.Name == "get_PropertyName"));

			var baseRendererInstance = (GenericInstanceType)rendererType.BaseType;
			var baseOnElemPropChanged = new MethodReference("OnElementPropertyChanged", mod.TypeSystem.Void, baseRendererInstance)
			{
				HasThis = true,
				Parameters =
				{
					new ParameterDefinition(objectTypeRef),
					new ParameterDefinition(propChangedArgsRef)
				}
			};

			var onElemChangedOrig = rendererType.Methods.First(m => m.Name == "OnElementChanged");
			var getControlMethod = onElemChangedOrig.Body.Instructions
				.Select(i => i.Operand as MethodReference)
				.First(mr => mr != null && mr.Name == "get_Control");
			var getElementMethod = new MethodReference("get_Element", baseRendererInstance.ElementType.Resolve().GenericParameters[0], baseRendererInstance)
			{
				HasThis = true
			};

			var xfQrTypeDef = coreAsm.MainModule.Types.First(t => t.FullName == "TransportMobileClient.Views.QrCodePreview");
			var xfGetTopText = mod.ImportReference(xfQrTypeDef.Methods.First(m => m.Name == "get_TopText"));
			var xfGetBottomText = mod.ImportReference(xfQrTypeDef.Methods.First(m => m.Name == "get_BottomText"));
			var androidSetTopText = previewType.Methods.First(m => m.Name == "set_TopText");

			var onPropChangedMethod = new MethodDefinition(
				"OnElementPropertyChanged",
				MethodAttributes.Family | MethodAttributes.HideBySig | MethodAttributes.Virtual,
				mod.TypeSystem.Void);
			onPropChangedMethod.Parameters.Add(new ParameterDefinition("sender", ParameterAttributes.None, objectTypeRef));
			onPropChangedMethod.Parameters.Add(new ParameterDefinition("e", ParameterAttributes.None, propChangedArgsRef));
			{
				var il = onPropChangedMethod.Body.GetILProcessor();
				var lRet = il.Create(OpCodes.Ret);
				var lCheckTop = il.Create(OpCodes.Ldarg_2);

				il.Append(il.Create(OpCodes.Ldarg_0));
				il.Append(il.Create(OpCodes.Ldarg_1));
				il.Append(il.Create(OpCodes.Ldarg_2));
				il.Append(il.Create(OpCodes.Call, baseOnElemPropChanged));

				il.Append(il.Create(OpCodes.Ldarg_0));
				il.Append(il.Create(OpCodes.Call, getControlMethod));
				il.Append(il.Create(OpCodes.Brfalse_S, lRet));

				il.Append(il.Create(OpCodes.Ldarg_0));
				il.Append(il.Create(OpCodes.Call, getElementMethod));
				il.Append(il.Create(OpCodes.Brfalse_S, lRet));

				// if (e.PropertyName == "BottomText") Control.BottomText = Element.BottomText;
				il.Append(il.Create(OpCodes.Ldarg_2));
				il.Append(il.Create(OpCodes.Callvirt, getPropertyNameMethod));
				il.Append(il.Create(OpCodes.Ldstr, "BottomText"));
				il.Append(il.Create(OpCodes.Call, stringOpEqMethod));
				il.Append(il.Create(OpCodes.Brfalse_S, lCheckTop));

				il.Append(il.Create(OpCodes.Ldarg_0));
				il.Append(il.Create(OpCodes.Call, getControlMethod));
				il.Append(il.Create(OpCodes.Ldarg_0));
				il.Append(il.Create(OpCodes.Call, getElementMethod));
				il.Append(il.Create(OpCodes.Callvirt, xfGetBottomText));
				il.Append(il.Create(OpCodes.Callvirt, setBottomText));
				il.Append(il.Create(OpCodes.Ret));

				// if (e.PropertyName == "TopText") Control.TopText = Element.TopText;
				il.Append(lCheckTop);
				il.Append(il.Create(OpCodes.Callvirt, getPropertyNameMethod));
				il.Append(il.Create(OpCodes.Ldstr, "TopText"));
				il.Append(il.Create(OpCodes.Call, stringOpEqMethod));
				il.Append(il.Create(OpCodes.Brfalse_S, lRet));

				il.Append(il.Create(OpCodes.Ldarg_0));
				il.Append(il.Create(OpCodes.Call, getControlMethod));
				il.Append(il.Create(OpCodes.Ldarg_0));
				il.Append(il.Create(OpCodes.Call, getElementMethod));
				il.Append(il.Create(OpCodes.Callvirt, xfGetTopText));
				il.Append(il.Create(OpCodes.Callvirt, androidSetTopText));

				il.Append(lRet);
			}
			rendererType.Methods.Add(onPropChangedMethod);
		}

		asm.Write(outputDll);
		Console.WriteLine("Patched successfully: " + outputDll);
	}
}
