using System;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class Program
{
	static void WidenBranches(MethodBody body)
	{
		foreach (var i in body.Instructions)
		{
			if (i.OpCode == OpCodes.Br_S) i.OpCode = OpCodes.Br;
			else if (i.OpCode == OpCodes.Brfalse_S) i.OpCode = OpCodes.Brfalse;
			else if (i.OpCode == OpCodes.Brtrue_S) i.OpCode = OpCodes.Brtrue;
			else if (i.OpCode == OpCodes.Beq_S) i.OpCode = OpCodes.Beq;
			else if (i.OpCode == OpCodes.Bne_Un_S) i.OpCode = OpCodes.Bne_Un;
			else if (i.OpCode == OpCodes.Bge_S) i.OpCode = OpCodes.Bge;
			else if (i.OpCode == OpCodes.Bge_Un_S) i.OpCode = OpCodes.Bge_Un;
			else if (i.OpCode == OpCodes.Bgt_S) i.OpCode = OpCodes.Bgt;
			else if (i.OpCode == OpCodes.Bgt_Un_S) i.OpCode = OpCodes.Bgt_Un;
			else if (i.OpCode == OpCodes.Ble_S) i.OpCode = OpCodes.Ble;
			else if (i.OpCode == OpCodes.Ble_Un_S) i.OpCode = OpCodes.Ble_Un;
			else if (i.OpCode == OpCodes.Blt_S) i.OpCode = OpCodes.Blt;
			else if (i.OpCode == OpCodes.Blt_Un_S) i.OpCode = OpCodes.Blt_Un;
			else if (i.OpCode == OpCodes.Leave_S) i.OpCode = OpCodes.Leave;
		}
	}

	static TypeReference MapCoreType(ModuleDefinition mod, TypeReference t)
	{
		return t.FullName switch
		{
			"System.Void" => mod.TypeSystem.Void,
			"System.Object" => mod.TypeSystem.Object,
			"System.Boolean" => mod.TypeSystem.Boolean,
			"System.Int32" => mod.TypeSystem.Int32,
			"System.Int64" => mod.TypeSystem.Int64,
			"System.String" => mod.TypeSystem.String,
			"System.IntPtr" => mod.TypeSystem.IntPtr,
			_ => mod.ImportReference(t)
		};
	}

	static MethodReference ImportCoreMethod(ModuleDefinition mod, MethodDefinition m)
	{
		var mr = new MethodReference(m.Name, MapCoreType(mod, m.ReturnType), mod.ImportReference(m.DeclaringType))
		{
			HasThis = m.HasThis,
			ExplicitThis = m.ExplicitThis,
			CallingConvention = m.CallingConvention
		};
		foreach (var p in m.Parameters)
			mr.Parameters.Add(new ParameterDefinition(p.Name, p.Attributes, MapCoreType(mod, p.ParameterType)));
		return mr;
	}

	static void Main(string[] args)
	{
		string dllsDir = Path.GetFullPath(args.Length > 0 ? args[0] : "work/dlls");
		string inputDll = Path.Combine(dllsDir, "TransportMobileClient.Android.dll");
		string outputDll = Path.GetFullPath(args.Length > 1 ? args[1] : "work/patched_android.dll");
		string builtCoreDll = args.Length > 2
			? Path.GetFullPath(args[2])
			: Path.GetFullPath("src/TransportMobileClient/bin/Release/netstandard2.1/TransportMobileClient.dll");

		var resolver = new DefaultAssemblyResolver();
		resolver.AddSearchDirectory(dllsDir);

		using var asm = AssemblyDefinition.ReadAssembly(inputDll, new ReaderParameters { AssemblyResolver = resolver });
		var mod = asm.MainModule;

		using var coreAsm = File.Exists(builtCoreDll)
			? AssemblyDefinition.ReadAssembly(builtCoreDll, new ReaderParameters { AssemblyResolver = resolver })
			: resolver.Resolve(AssemblyNameReference.Parse("TransportMobileClient"));
		var coreMod = coreAsm.MainModule;

		var mscorlibAsm = resolver.Resolve(AssemblyNameReference.Parse("mscorlib"));
		var mscorlibMod = mscorlibAsm.MainModule;

		var previewType = mod.Types.First(t => t.FullName == "TransportMobileClient.Droid.Controls.QrCodeScanning.AndroidQrCodePreview");
		var rendererType = mod.Types.First(t => t.FullName == "TransportMobileClient.Droid.Controls.QrCodeScanning.QrCodePreviewRenderer");
		var mainActivityType = mod.Types.First(t => t.FullName == "TransportMobileClient.Droid.MainActivity");

		// Diag helpers from built TransportMobileClient.dll
		var diagType = coreMod.Types.First(t => t.FullName == "TransportMobileClient.Utils.Diag");
		var diagIsEnabledMethod = ImportCoreMethod(mod, diagType.Methods.First(m => m.Name == "IsEnabled"));
		var diagWriteNativeMethod = ImportCoreMethod(mod, diagType.Methods.First(m => m.Name == "WriteNative"));
		var diagWriteObjMethod = ImportCoreMethod(mod, diagType.Methods.First(m => m.Name == "WriteObj"));
		var diagWriteNativeExMethod = ImportCoreMethod(mod, diagType.Methods.First(m => m.Name == "WriteNativeEx"));
		var diagRegisterNativeViewMethod = ImportCoreMethod(mod, diagType.Methods.First(m => m.Name == "RegisterNativeView"));
		var diagGetFormatterMethod = ImportCoreMethod(mod, diagType.Methods.First(m => m.Name == "get_NativePreviewFormatter"));
		var diagSetFormatterMethod = ImportCoreMethod(mod, diagType.Methods.First(m => m.Name == "set_NativePreviewFormatter"));
		var diagFormatNativePreviewStateMethod = ImportCoreMethod(mod, diagType.Methods.First(m => m.Name == "FormatNativePreviewState"));
		var diagWarmupStartMethod = ImportCoreMethod(mod, diagType.Methods.First(m => m.Name == "WarmupStart"));
		var diagWarmupEndMethod = ImportCoreMethod(mod, diagType.Methods.First(m => m.Name == "WarmupEnd"));
		var diagObjTagMethod = ImportCoreMethod(mod, diagType.Methods.First(m => m.Name == "ObjTag"));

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
		var stringType = mscorlibMod.Types.First(t => t.FullName == "System.String");
		var stringEqualsMethod = mod.ImportReference(stringType.Methods.First(m => m.Name == "Equals" && m.Parameters.Count == 2 && m.Parameters[0].ParameterType.MetadataType == MetadataType.String && m.Parameters[1].ParameterType.MetadataType == MetadataType.String));
		var stringOpEqMethod = mod.ImportReference(stringType.Methods.First(m => m.Name == "op_Equality"));
		var stringConcat2Method = mod.ImportReference(stringType.Methods.First(m => m.Name == "Concat" && m.Parameters.Count == 2 && m.Parameters[0].ParameterType.MetadataType == MetadataType.String && m.Parameters[1].ParameterType.MetadataType == MetadataType.String));
		var stringConcat3Method = mod.ImportReference(stringType.Methods.First(m => m.Name == "Concat" && m.Parameters.Count == 3 && m.Parameters[0].ParameterType.MetadataType == MetadataType.String && m.Parameters[1].ParameterType.MetadataType == MetadataType.String && m.Parameters[2].ParameterType.MetadataType == MetadataType.String));
		var objectType = mscorlibMod.Types.First(t => t.FullName == "System.Object");
		var objectTypeRef = mod.ImportReference(objectType);
		var objectToStringMethod = mod.ImportReference(objectType.Methods.First(m => m.Name == "ToString" && m.Parameters.Count == 0));
		var exceptionType = mscorlibMod.Types.First(t => t.FullName == "System.Exception");
		var exceptionTypeRef = mod.ImportReference(exceptionType);
		var exGetMessageMethod = mod.ImportReference(exceptionType.Methods.First(m => m.Name == "get_Message"));

		var setVisibilityMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "set_Visibility"));
		var getVisibilityMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "get_Visibility"));
		var getWindowVisibilityMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "get_WindowVisibility"));
		var getIsAttachedToWindowMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "get_IsAttachedToWindow"));
		var getViewContextMethod = mod.ImportReference(viewType.Methods.First(m => m.Name == "get_Context"));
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
		var contextType = monoAndroidMod.Types.First(t => t.FullName == "Android.Content.Context");
		var contextRef = mod.ImportReference(contextType);
		var contextWrapperType = monoAndroidMod.Types.First(t => t.FullName == "Android.Content.ContextWrapper");
		var contextWrapperRef = mod.ImportReference(contextWrapperType);
		var getBaseContextMethod = mod.ImportReference(contextWrapperType.Methods.First(m => m.Name == "get_BaseContext"));
		var activityType = monoAndroidMod.Types.First(t => t.FullName == "Android.App.Activity");
		var activityRef = mod.ImportReference(activityType);
		var textureViewType = monoAndroidMod.Types.First(t => t.FullName == "Android.Views.TextureView");
		var textureViewRef = mod.ImportReference(textureViewType);
		var getTextureIsAvailableMethod = mod.ImportReference(textureViewType.Methods.First(m => m.Name == "get_IsAvailable"));

		var viewGroupType = monoAndroidMod.Types.First(t => t.FullName == "Android.Views.ViewGroup");
		var addChildViewAddedMethod = mod.ImportReference(viewGroupType.Methods.First(m => m.Name == "add_ChildViewAdded"));
		var removeChildViewAddedMethod = mod.ImportReference(viewGroupType.Methods.First(m => m.Name == "remove_ChildViewAdded"));
		var getChildCountMethod = mod.ImportReference(viewGroupType.Methods.First(m => m.Name == "get_ChildCount"));
		var getChildAtMethod = mod.ImportReference(viewGroupType.Methods.First(m => m.Name == "GetChildAt" && m.Parameters.Count == 1));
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

		var diagFmtDelegateType = diagType.NestedTypes.First(t => t.Name == "NativePreviewFormatterDelegate");
		var diagFmtDelegateCtor = ImportCoreMethod(mod, diagFmtDelegateType.Methods.First(m => m.IsConstructor));

		var actionType = mscorlibMod.Types.First(t => t.FullName == "System.Action");
		var actionCtor = mod.ImportReference(actionType.Methods.First(m => m.IsConstructor && m.Parameters.Count == 2));
		var runnableType = monoAndroidMod.Types.First(t => t.FullName == "Java.Lang.Runnable");
		var runnableRef = mod.ImportReference(runnableType);
		var runnableCtor = mod.ImportReference(runnableType.Methods.First(m => m.IsConstructor && m.Parameters.Count == 1 && m.Parameters[0].ParameterType.FullName == "System.Action"));

		var unbindMethod = mod.ImportReference(processCameraProviderType.Methods.First(m => m.Name == "Unbind" && m.Parameters.Count == 1));
		var useCaseRef = mod.ImportReference(useCaseType);
		var useCaseArrayRef = new ArrayType(useCaseRef);

		var getComponentActivityLifecycleMethod = mod.ImportReference(componentActivityType.Methods.First(m => m.Name == "get_Lifecycle"));
		var getLifecycleCurrentStateMethod = mod.ImportReference(lifecycleType.Methods.First(m => m.Name == "get_CurrentState"));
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
		var getPreviewStreamStateMethod = mod.ImportReference(previewViewType.Methods.First(m => m.Name == "get_PreviewStreamState"));

		var liveDataCoreAsm = resolver.Resolve(AssemblyNameReference.Parse("Xamarin.AndroidX.Lifecycle.LiveData.Core"));
		var liveDataType = liveDataCoreAsm.MainModule.Types.First(t => t.FullName == "AndroidX.Lifecycle.LiveData");
		var liveDataRef = mod.ImportReference(liveDataType);
		var getLiveDataValueMethod = mod.ImportReference(liveDataType.Methods.First(m => m.Name == "get_Value"));

		var startCameraScanningMethod = previewType.Methods.First(m => m.Name == "StartCameraScanning");
		var getCameraProviderMethod = previewType.Methods.First(m => m.Name == "GetCameraProvider");
		var getCameraSelectorMethod = previewType.Methods.First(m => m.Name == "GetCameraSelector");

		// Reuse exact existing CameraX/Guava/Core references from original methods
		var cameraProviderGetInstanceMethod = startCameraScanningMethod.Body.Instructions
			.Select(i => i.Operand as MethodReference)
			.First(mr => mr != null && mr.Name == "GetInstance" && mr.DeclaringType.Name == "ProcessCameraProvider");
		var contextCompatGetMainExecutorMethod = startCameraScanningMethod.Body.Instructions
			.Select(i => i.Operand as MethodReference)
			.First(mr => mr != null && mr.Name == "GetMainExecutor");
		var listenableFutureAddListenerMethod = startCameraScanningMethod.Body.Instructions
			.Select(i => i.Operand as MethodReference)
			.First(mr => mr != null && mr.Name == "AddListener");
		var listenableFutureRef = listenableFutureAddListenerMethod.DeclaringType;
		var iFutureGetMethod = getCameraProviderMethod.Body.Instructions
			.Select(i => i.Operand as MethodReference)
			.First(mr => mr != null && mr.Name == "Get");
		var getDefaultBackCamMethod = getCameraSelectorMethod.Body.Instructions
			.Select(i => i.Operand as MethodReference)
			.First(mr => mr != null && mr.Name == "get_DefaultBackCamera");
		var getDefaultFrontCamMethod = getCameraSelectorMethod.Body.Instructions
			.Select(i => i.Operand as MethodReference)
			.First(mr => mr != null && mr.Name == "get_DefaultFrontCamera");
		var hasCameraMethod = getCameraSelectorMethod.Body.Instructions
			.Select(i => i.Operand as MethodReference)
			.First(mr => mr != null && mr.Name == "HasCamera");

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

		// Helper: FindActivity(Context ctx) -> walks ContextWrapper.BaseContext up to 16 steps
		var findActivityMethod = new MethodDefinition("FindActivity", MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.HideBySig, activityRef);
		findActivityMethod.Parameters.Add(new ParameterDefinition("ctx", ParameterAttributes.None, contextRef));
		{
			findActivityMethod.Body.InitLocals = true;
			var vGuard = new VariableDefinition(mod.TypeSystem.Int32);
			var vAct = new VariableDefinition(activityRef);
			var vCw = new VariableDefinition(contextWrapperRef);
			findActivityMethod.Body.Variables.Add(vGuard);
			findActivityMethod.Body.Variables.Add(vAct);
			findActivityMethod.Body.Variables.Add(vCw);
			var il = findActivityMethod.Body.GetILProcessor();

			var lLoop = il.Create(OpCodes.Ldarg_0);
			var lRetNull = il.Create(OpCodes.Ldnull);
			var lNotAct = il.Create(OpCodes.Ldarg_0);
			var lRetAct = il.Create(OpCodes.Ldloc_1);

			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Stloc_0));

			il.Append(lLoop);
			il.Append(il.Create(OpCodes.Brfalse, lRetNull));
			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Ldc_I4, 16));
			il.Append(il.Create(OpCodes.Bge, lRetNull));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Isinst, activityRef));
			il.Append(il.Create(OpCodes.Stloc_1));
			il.Append(il.Create(OpCodes.Ldloc_1));
			il.Append(il.Create(OpCodes.Brtrue, lRetAct));

			il.Append(lNotAct);
			il.Append(il.Create(OpCodes.Isinst, contextWrapperRef));
			il.Append(il.Create(OpCodes.Stloc_2));
			il.Append(il.Create(OpCodes.Ldloc_2));
			il.Append(il.Create(OpCodes.Brfalse, lRetNull));

			il.Append(il.Create(OpCodes.Ldloc_2));
			il.Append(il.Create(OpCodes.Callvirt, getBaseContextMethod));
			il.Append(il.Create(OpCodes.Starg, findActivityMethod.Parameters[0]));
			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Ldc_I4_1));
			il.Append(il.Create(OpCodes.Add));
			il.Append(il.Create(OpCodes.Stloc_0));
			il.Append(il.Create(OpCodes.Br, lLoop));

			il.Append(lRetAct);
			il.Append(il.Create(OpCodes.Ret));

			il.Append(lRetNull);
			il.Append(il.Create(OpCodes.Ret));
		}
		previewType.Methods.Add(findActivityMethod);

		// Helper: GetLifecycleState(Activity act) -> string
		var getLifecycleStateMethod = new MethodDefinition("GetLifecycleState", MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.HideBySig, mod.TypeSystem.String);
		getLifecycleStateMethod.Parameters.Add(new ParameterDefinition("act", ParameterAttributes.None, activityRef));
		{
			getLifecycleStateMethod.Body.InitLocals = true;
			var vCa = new VariableDefinition(componentActivityRef);
			var vLc = new VariableDefinition(mod.ImportReference(lifecycleType));
			var vSt = new VariableDefinition(objectTypeRef);
			getLifecycleStateMethod.Body.Variables.Add(vCa);
			getLifecycleStateMethod.Body.Variables.Add(vLc);
			getLifecycleStateMethod.Body.Variables.Add(vSt);
			var il = getLifecycleStateMethod.Body.GetILProcessor();

			var lRetNull = il.Create(OpCodes.Ldstr, "null");
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Isinst, componentActivityRef));
			il.Append(il.Create(OpCodes.Stloc_0));
			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Brfalse, lRetNull));
			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Callvirt, getComponentActivityLifecycleMethod));
			il.Append(il.Create(OpCodes.Stloc_1));
			il.Append(il.Create(OpCodes.Ldloc_1));
			il.Append(il.Create(OpCodes.Brfalse, lRetNull));
			il.Append(il.Create(OpCodes.Ldloc_1));
			il.Append(il.Create(OpCodes.Callvirt, getLifecycleCurrentStateMethod));
			il.Append(il.Create(OpCodes.Stloc_2));
			il.Append(il.Create(OpCodes.Ldloc_2));
			il.Append(il.Create(OpCodes.Brfalse, lRetNull));
			il.Append(il.Create(OpCodes.Ldloc_2));
			il.Append(il.Create(OpCodes.Callvirt, objectToStringMethod));
			il.Append(il.Create(OpCodes.Ret));
			il.Append(lRetNull);
			il.Append(il.Create(OpCodes.Ret));
		}
		previewType.Methods.Add(getLifecycleStateMethod);

		// Helper: DumpNativeState() -> string (wrapped in try/catch)
		var dumpNativeStateMethod = new MethodDefinition("DumpNativeState", MethodAttributes.Public | MethodAttributes.HideBySig, mod.TypeSystem.String);
		{
			dumpNativeStateMethod.Body.InitLocals = true;
			var vPvW = new VariableDefinition(mod.TypeSystem.Int32);         // 0
			var vPvH = new VariableDefinition(mod.TypeSystem.Int32);         // 1
			var vPvCh = new VariableDefinition(mod.TypeSystem.Int32);        // 2
			var vChW = new VariableDefinition(mod.TypeSystem.Int32);         // 3
			var vChH = new VariableDefinition(mod.TypeSystem.Int32);         // 4
			var vTexAvail = new VariableDefinition(mod.TypeSystem.Boolean);  // 5
			var vStream = new VariableDefinition(mod.TypeSystem.String);     // 6
			var vViewAct = new VariableDefinition(activityRef);              // 7
			var vCurAct = new VariableDefinition(activityRef);               // 8
			var vResult = new VariableDefinition(mod.TypeSystem.String);     // 9
			var vLd = new VariableDefinition(liveDataRef);                   // 10
			var vLdVal = new VariableDefinition(objectTypeRef);              // 11
			var vCh0 = new VariableDefinition(mod.ImportReference(viewType));// 12
			var vTv = new VariableDefinition(textureViewRef);                // 13
			var vEx = new VariableDefinition(exceptionTypeRef);              // 14
			dumpNativeStateMethod.Body.Variables.Add(vPvW);
			dumpNativeStateMethod.Body.Variables.Add(vPvH);
			dumpNativeStateMethod.Body.Variables.Add(vPvCh);
			dumpNativeStateMethod.Body.Variables.Add(vChW);
			dumpNativeStateMethod.Body.Variables.Add(vChH);
			dumpNativeStateMethod.Body.Variables.Add(vTexAvail);
			dumpNativeStateMethod.Body.Variables.Add(vStream);
			dumpNativeStateMethod.Body.Variables.Add(vViewAct);
			dumpNativeStateMethod.Body.Variables.Add(vCurAct);
			dumpNativeStateMethod.Body.Variables.Add(vResult);
			dumpNativeStateMethod.Body.Variables.Add(vLd);
			dumpNativeStateMethod.Body.Variables.Add(vLdVal);
			dumpNativeStateMethod.Body.Variables.Add(vCh0);
			dumpNativeStateMethod.Body.Variables.Add(vTv);
			dumpNativeStateMethod.Body.Variables.Add(vEx);

			var il = dumpNativeStateMethod.Body.GetILProcessor();
			var lTryStart = il.Create(OpCodes.Ldc_I4_0);
			var lRet = il.Create(OpCodes.Ldloc, vResult);
			var lAfterPv = il.Create(OpCodes.Ldarg_0);
			var lSkipLdVal = il.Create(OpCodes.Ldloc, vPvCh);
			var lSkipChild = il.Create(OpCodes.Ldarg_0);
			var lCatchStart = il.Create(OpCodes.Stloc, vEx);

			il.Append(lTryStart);
			il.Append(il.Create(OpCodes.Stloc, vPvW));
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Stloc, vPvH));
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Stloc, vPvCh));
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Stloc, vChW));
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Stloc, vChH));
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Stloc, vTexAvail));
			il.Append(il.Create(OpCodes.Ldstr, "pvNull"));
			il.Append(il.Create(OpCodes.Stloc, vStream));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fPreviewView));
			il.Append(il.Create(OpCodes.Brfalse, lAfterPv));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fPreviewView));
			il.Append(il.Create(OpCodes.Callvirt, getWidthMethod));
			il.Append(il.Create(OpCodes.Stloc, vPvW));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fPreviewView));
			il.Append(il.Create(OpCodes.Callvirt, getHeightMethod));
			il.Append(il.Create(OpCodes.Stloc, vPvH));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fPreviewView));
			il.Append(il.Create(OpCodes.Callvirt, getChildCountMethod));
			il.Append(il.Create(OpCodes.Stloc, vPvCh));

			il.Append(il.Create(OpCodes.Ldstr, "ldNull"));
			il.Append(il.Create(OpCodes.Stloc, vStream));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fPreviewView));
			il.Append(il.Create(OpCodes.Callvirt, getPreviewStreamStateMethod));
			il.Append(il.Create(OpCodes.Stloc, vLd));
			il.Append(il.Create(OpCodes.Ldloc, vLd));
			il.Append(il.Create(OpCodes.Brfalse, lSkipLdVal));
			il.Append(il.Create(OpCodes.Ldstr, "null"));
			il.Append(il.Create(OpCodes.Stloc, vStream));
			il.Append(il.Create(OpCodes.Ldloc, vLd));
			il.Append(il.Create(OpCodes.Callvirt, getLiveDataValueMethod));
			il.Append(il.Create(OpCodes.Stloc, vLdVal));
			il.Append(il.Create(OpCodes.Ldloc, vLdVal));
			il.Append(il.Create(OpCodes.Brfalse, lSkipLdVal));
			il.Append(il.Create(OpCodes.Ldloc, vLdVal));
			il.Append(il.Create(OpCodes.Callvirt, objectToStringMethod));
			il.Append(il.Create(OpCodes.Stloc, vStream));

			il.Append(lSkipLdVal);
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Ble, lAfterPv));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fPreviewView));
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Callvirt, getChildAtMethod));
			il.Append(il.Create(OpCodes.Stloc, vCh0));
			il.Append(il.Create(OpCodes.Ldloc, vCh0));
			il.Append(il.Create(OpCodes.Brfalse, lAfterPv));
			il.Append(il.Create(OpCodes.Ldloc, vCh0));
			il.Append(il.Create(OpCodes.Callvirt, getWidthMethod));
			il.Append(il.Create(OpCodes.Stloc, vChW));
			il.Append(il.Create(OpCodes.Ldloc, vCh0));
			il.Append(il.Create(OpCodes.Callvirt, getHeightMethod));
			il.Append(il.Create(OpCodes.Stloc, vChH));
			il.Append(il.Create(OpCodes.Ldloc, vCh0));
			il.Append(il.Create(OpCodes.Isinst, textureViewRef));
			il.Append(il.Create(OpCodes.Stloc, vTv));
			il.Append(il.Create(OpCodes.Ldloc, vTv));
			il.Append(il.Create(OpCodes.Brfalse, lAfterPv));
			il.Append(il.Create(OpCodes.Ldloc, vTv));
			il.Append(il.Create(OpCodes.Callvirt, getTextureIsAvailableMethod));
			il.Append(il.Create(OpCodes.Stloc, vTexAvail));

			il.Append(lAfterPv);
			il.Append(il.Create(OpCodes.Call, getViewContextMethod));
			il.Append(il.Create(OpCodes.Call, findActivityMethod));
			il.Append(il.Create(OpCodes.Stloc, vViewAct));
			il.Append(il.Create(OpCodes.Call, getCurrentActivityMethod));
			il.Append(il.Create(OpCodes.Stloc, vCurAct));

			// Call Diag.FormatNativePreviewState(...)
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fDisposed));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fIsPaused));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fIsMiniMode));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fCamera));
			il.Append(il.Create(OpCodes.Ldnull));
			il.Append(il.Create(OpCodes.Cgt_Un));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fCameraProvider));
			il.Append(il.Create(OpCodes.Ldnull));
			il.Append(il.Create(OpCodes.Cgt_Un));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fBoundUseCases));
			il.Append(il.Create(OpCodes.Ldnull));
			il.Append(il.Create(OpCodes.Cgt_Un));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Callvirt, getIsAttachedToWindowMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Callvirt, getWindowVisibilityMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Callvirt, getVisibilityMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Callvirt, getWidthMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Callvirt, getHeightMethod));
			il.Append(il.Create(OpCodes.Ldloc, vPvW));
			il.Append(il.Create(OpCodes.Ldloc, vPvH));
			il.Append(il.Create(OpCodes.Ldloc, vPvCh));
			il.Append(il.Create(OpCodes.Ldloc, vStream));
			il.Append(il.Create(OpCodes.Ldloc, vTexAvail));
			il.Append(il.Create(OpCodes.Ldloc, vChW));
			il.Append(il.Create(OpCodes.Ldloc, vChH));
			il.Append(il.Create(OpCodes.Ldloc, vViewAct));
			il.Append(il.Create(OpCodes.Ldloc, vViewAct));
			il.Append(il.Create(OpCodes.Call, getLifecycleStateMethod));
			il.Append(il.Create(OpCodes.Ldloc, vCurAct));
			il.Append(il.Create(OpCodes.Ldloc, vCurAct));
			il.Append(il.Create(OpCodes.Call, getLifecycleStateMethod));
			il.Append(il.Create(OpCodes.Call, diagFormatNativePreviewStateMethod));
			il.Append(il.Create(OpCodes.Stloc, vResult));
			il.Append(il.Create(OpCodes.Leave, lRet));

			il.Append(lCatchStart);
			il.Append(il.Create(OpCodes.Ldstr, "dumpErr:"));
			il.Append(il.Create(OpCodes.Ldloc, vEx));
			il.Append(il.Create(OpCodes.Callvirt, exGetMessageMethod));
			il.Append(il.Create(OpCodes.Call, stringConcat2Method));
			il.Append(il.Create(OpCodes.Stloc, vResult));
			il.Append(il.Create(OpCodes.Leave, lRet));

			dumpNativeStateMethod.Body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Catch)
			{
				CatchType = exceptionTypeRef,
				TryStart = lTryStart,
				TryEnd = lCatchStart,
				HandlerStart = lCatchStart,
				HandlerEnd = lRet
			});

			il.Append(lRet);
			il.Append(il.Create(OpCodes.Ret));
		}
		previewType.Methods.Add(dumpNativeStateMethod);

		// Helper: public static string DumpObject(object obj)
		var dumpObjectMethod = new MethodDefinition("DumpObject", MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, mod.TypeSystem.String);
		dumpObjectMethod.Parameters.Add(new ParameterDefinition("obj", ParameterAttributes.None, objectTypeRef));
		{
			dumpObjectMethod.Body.InitLocals = true;
			var vP = new VariableDefinition(previewType);
			dumpObjectMethod.Body.Variables.Add(vP);
			var il = dumpObjectMethod.Body.GetILProcessor();
			var lNotPrev = il.Create(OpCodes.Ldarg_0);
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Isinst, previewType));
			il.Append(il.Create(OpCodes.Stloc_0));
			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Brfalse, lNotPrev));
			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Call, dumpNativeStateMethod));
			il.Append(il.Create(OpCodes.Ret));
			il.Append(lNotPrev);
			il.Append(il.Create(OpCodes.Call, diagObjTagMethod));
			il.Append(il.Create(OpCodes.Ret));
		}
		previewType.Methods.Add(dumpObjectMethod);

		// Helper: private void LogNative(string where)
		var logNativeMethod = new MethodDefinition("LogNative", MethodAttributes.Private | MethodAttributes.HideBySig, mod.TypeSystem.Void);
		logNativeMethod.Parameters.Add(new ParameterDefinition("where", ParameterAttributes.None, mod.TypeSystem.String));
		{
			var il = logNativeMethod.Body.GetILProcessor();
			var lRet = il.Create(OpCodes.Ret);
			il.Append(il.Create(OpCodes.Call, diagIsEnabledMethod));
			il.Append(il.Create(OpCodes.Brfalse, lRet));
			il.Append(il.Create(OpCodes.Ldstr, "CamNative"));
			il.Append(il.Create(OpCodes.Ldarg_1));
			il.Append(il.Create(OpCodes.Ldstr, " | "));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Call, dumpNativeStateMethod));
			il.Append(il.Create(OpCodes.Call, stringConcat3Method));
			il.Append(il.Create(OpCodes.Call, diagWriteNativeMethod));
			il.Append(lRet);
		}
		previewType.Methods.Add(logNativeMethod);

		// Add helper method ForceRelayout()
		var forceRelayoutMethod = new MethodDefinition("ForceRelayout", MethodAttributes.Private | MethodAttributes.HideBySig, mod.TypeSystem.Void);
		{
			forceRelayoutMethod.Body.InitLocals = true;
			forceRelayoutMethod.Body.Variables.Add(new VariableDefinition(mod.TypeSystem.Int32));
			forceRelayoutMethod.Body.Variables.Add(new VariableDefinition(mod.TypeSystem.Int32));
			var il = forceRelayoutMethod.Body.GetILProcessor();
			var lRet = il.Create(OpCodes.Ret);

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldstr, "ForceRelayout"));
			il.Append(il.Create(OpCodes.Call, logNativeMethod));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fDisposed));
			il.Append(il.Create(OpCodes.Brtrue, lRet));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Callvirt, getWidthMethod));
			il.Append(il.Create(OpCodes.Stloc_0));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Callvirt, getHeightMethod));
			il.Append(il.Create(OpCodes.Stloc_1));

			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Ble, lRet));
			il.Append(il.Create(OpCodes.Ldloc_1));
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Ble, lRet));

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
			il.Append(il.Create(OpCodes.Ldstr, "OnPreviewChildAdded"));
			il.Append(il.Create(OpCodes.Call, logNativeMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fDisposed));
			il.Append(il.Create(OpCodes.Brtrue, lRet));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fRelayoutRunnable));
			il.Append(il.Create(OpCodes.Brfalse, lRet));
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
			pauseMiniMethod.Body.InitLocals = true;
			var vEx = new VariableDefinition(exceptionTypeRef);
			pauseMiniMethod.Body.Variables.Add(vEx);
			var il = pauseMiniMethod.Body.GetILProcessor();
			var skipRemoveCb = il.Create(OpCodes.Ldarg_0);
			var tryStart = il.Create(OpCodes.Ldarg_0);
			var afterTry = il.Create(OpCodes.Ldarg_0);
			var lEndTry = il.Create(OpCodes.Leave, afterTry);
			var tryEnd = il.Create(OpCodes.Stloc_0);

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldstr, "PauseMini:enter"));
			il.Append(il.Create(OpCodes.Call, logNativeMethod));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldc_I4_1));
			il.Append(il.Create(OpCodes.Stfld, fIsPaused));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fRelayoutRunnable));
			il.Append(il.Create(OpCodes.Brfalse, skipRemoveCb));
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
			il.Append(il.Create(OpCodes.Brfalse, lEndTry));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fBoundUseCases));
			il.Append(il.Create(OpCodes.Brfalse, lEndTry));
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
			il.Append(il.Create(OpCodes.Ldstr, "CamNative"));
			il.Append(il.Create(OpCodes.Ldstr, "PauseMini unbind error"));
			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Callvirt, objectToStringMethod));
			il.Append(il.Create(OpCodes.Call, diagWriteNativeExMethod));
			il.Append(il.Create(OpCodes.Leave, afterTry));

			pauseMiniMethod.Body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Catch)
			{
				CatchType = exceptionTypeRef,
				TryStart = tryStart,
				TryEnd = tryEnd,
				HandlerStart = tryEnd,
				HandlerEnd = afterTry
			});

			il.Append(afterTry);
			il.Append(il.Create(OpCodes.Ldstr, "PauseMini:done"));
			il.Append(il.Create(OpCodes.Call, logNativeMethod));
			il.Append(il.Create(OpCodes.Ret));
		}
		previewType.Methods.Add(pauseMiniMethod);

		// Add ResumeMini() -> if (!_disposed && _isPaused) { _isPaused = false; StartCameraScanning(); }
		var resumeMiniMethod = new MethodDefinition("ResumeMini", MethodAttributes.Private | MethodAttributes.HideBySig, mod.TypeSystem.Void);
		{
			var il = resumeMiniMethod.Body.GetILProcessor();
			var lRet = il.Create(OpCodes.Ret);
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldstr, "ResumeMini:enter"));
			il.Append(il.Create(OpCodes.Call, logNativeMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fDisposed));
			il.Append(il.Create(OpCodes.Brtrue, lRet));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fIsPaused));
			il.Append(il.Create(OpCodes.Brfalse, lRet));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Stfld, fIsPaused));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldstr, "ResumeMini:starting"));
			il.Append(il.Create(OpCodes.Call, logNativeMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Call, startCameraScanningMethod));
			il.Append(lRet);
		}
		previewType.Methods.Add(resumeMiniMethod);

		// 1. Patch BindControls: find _qrFrame, create _relayoutRunnable & _childAddedHandler, attach ChildViewAdded
		var bindControls = previewType.Methods.First(m => m.Name == "BindControls");
		{
			WidenBranches(bindControls.Body);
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

		// 1b. Patch Init: LogNative("Init:end")
		var initMethod = previewType.Methods.First(m => m.Name == "Init");
		{
			WidenBranches(initMethod.Body);
			var il = initMethod.Body.GetILProcessor();
			var ret = initMethod.Body.Instructions.Last();
			il.InsertBefore(ret, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ret, il.Create(OpCodes.Ldstr, "Init:end"));
			il.InsertBefore(ret, il.Create(OpCodes.Call, logNativeMethod));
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
			var skipTouchLabel = il.Create(OpCodes.Ldarg_0);

			il.Append(il.Create(OpCodes.Ldarg_1));
			il.Append(il.Create(OpCodes.Ldstr, "__MINI__"));
			il.Append(il.Create(OpCodes.Call, stringOpEqMethod));
			il.Append(il.Create(OpCodes.Brfalse, normalLabel));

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
			il.Append(il.Create(OpCodes.Brfalse, skipQrFrameLabel));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fQrFrame));
			il.Append(il.Create(OpCodes.Ldc_I4_8));
			il.Append(il.Create(OpCodes.Callvirt, setVisibilityMethod));

			il.Append(skipQrFrameLabel);
			il.Append(il.Create(OpCodes.Ldfld, fFlashlight));
			il.Append(il.Create(OpCodes.Brfalse, skipFlashLabel));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fFlashlight));
			il.Append(il.Create(OpCodes.Ldc_I4_8));
			il.Append(il.Create(OpCodes.Callvirt, setVisibilityMethod));

			il.Append(skipFlashLabel);
			il.Append(il.Create(OpCodes.Ldfld, fPreviewView));
			il.Append(il.Create(OpCodes.Brfalse, skipTouchLabel));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fPreviewView));
			il.Append(il.Create(OpCodes.Call, getCompatibleModeMethod));
			il.Append(il.Create(OpCodes.Callvirt, setImplementationModeMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fPreviewView));
			il.Append(il.Create(OpCodes.Ldnull));
			il.Append(il.Create(OpCodes.Callvirt, setOnTouchListenerMethod));

			il.Append(skipTouchLabel);
			il.Append(il.Create(OpCodes.Ldstr, "set_TopText(__MINI__)"));
			il.Append(il.Create(OpCodes.Call, logNativeMethod));
			il.Append(il.Create(OpCodes.Ret));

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
			il.Append(il.Create(OpCodes.Brfalse, lNormal));

			il.Append(il.Create(OpCodes.Ldarg_1));
			il.Append(il.Create(OpCodes.Ldstr, "__MINI_PAUSE__"));
			il.Append(il.Create(OpCodes.Call, stringOpEqMethod));
			il.Append(il.Create(OpCodes.Brfalse, lCheckResume));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldstr, "set_BottomText(PAUSE)"));
			il.Append(il.Create(OpCodes.Call, logNativeMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Call, pauseMiniMethod));
			il.Append(il.Create(OpCodes.Ret));

			il.Append(lCheckResume);
			il.Append(il.Create(OpCodes.Ldstr, "__MINI_RESUME__"));
			il.Append(il.Create(OpCodes.Call, stringOpEqMethod));
			il.Append(il.Create(OpCodes.Brfalse, lRet));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldstr, "set_BottomText(RESUME)"));
			il.Append(il.Create(OpCodes.Call, logNativeMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Call, resumeMiniMethod));
			il.Append(lRet);

			il.Append(lNormal);
			il.Append(il.Create(OpCodes.Ldfld, fBottomText));
			il.Append(il.Create(OpCodes.Ldarg_1));
			il.Append(il.Create(OpCodes.Callvirt, origSetText));
			il.Append(il.Create(OpCodes.Ret));
		}

		// 3b. Patch StartCameraScanning: reuse _cameraExecutor if already alive + LogNative
		{
			WidenBranches(startCameraScanningMethod.Body);
			var il = startCameraScanningMethod.Body.GetILProcessor();
			var firstStart = startCameraScanningMethod.Body.Instructions.First();
			il.InsertBefore(firstStart, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(firstStart, il.Create(OpCodes.Ldstr, "StartCameraScanning:enter"));
			il.InsertBefore(firstStart, il.Create(OpCodes.Call, logNativeMethod));

			var newExecCall = startCameraScanningMethod.Body.Instructions
				.First(i => i.Operand is MethodReference mr && mr.Name == "NewSingleThreadExecutor");
			var ldargBeforeExec = newExecCall.Previous;
			var stfldExec = newExecCall.Next;
			var afterStfld = stfldExec.Next;

			il.InsertBefore(ldargBeforeExec, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ldargBeforeExec, il.Create(OpCodes.Ldfld, fCameraExecutor));
			il.InsertBefore(ldargBeforeExec, il.Create(OpCodes.Brfalse, ldargBeforeExec));
			il.InsertBefore(ldargBeforeExec, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(ldargBeforeExec, il.Create(OpCodes.Ldfld, fCameraExecutor));
			il.InsertBefore(ldargBeforeExec, il.Create(OpCodes.Callvirt, getIsShutdownMethod));
			il.InsertBefore(ldargBeforeExec, il.Create(OpCodes.Brfalse, afterStfld));

			var lastRet = startCameraScanningMethod.Body.Instructions.Last();
			il.InsertBefore(lastRet, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(lastRet, il.Create(OpCodes.Ldstr, "StartCameraScanning:queued"));
			il.InsertBefore(lastRet, il.Create(OpCodes.Call, logNativeMethod));
		}

		// 4. Patch OnStartCameraScanning: check _disposed || _isPaused and store _cameraProvider + LogNative
		var onStartScanning = previewType.Methods.First(m => m.Name == "OnStartCameraScanning");
		{
			WidenBranches(onStartScanning.Body);
			var il = onStartScanning.Body.GetILProcessor();
			var first = onStartScanning.Body.Instructions.First();
			var lCheckPaused = il.Create(OpCodes.Ldarg_0);
			var lSkipLog = il.Create(OpCodes.Ldarg_0);

			il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(first, il.Create(OpCodes.Ldstr, "OnStartCameraScanning:enter"));
			il.InsertBefore(first, il.Create(OpCodes.Call, logNativeMethod));

			il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(first, il.Create(OpCodes.Ldfld, fDisposed));
			il.InsertBefore(first, il.Create(OpCodes.Brfalse, lCheckPaused));
			il.InsertBefore(first, lSkipLog);
			il.InsertBefore(first, il.Create(OpCodes.Ldstr, "OnStartCameraScanning:skip"));
			il.InsertBefore(first, il.Create(OpCodes.Call, logNativeMethod));
			il.InsertBefore(first, il.Create(OpCodes.Ret));

			il.InsertBefore(first, lCheckPaused);
			il.InsertBefore(first, il.Create(OpCodes.Ldfld, fIsPaused));
			il.InsertBefore(first, il.Create(OpCodes.Brfalse, first));
			il.InsertBefore(first, il.Create(OpCodes.Br, lSkipLog));

			// Find stloc.1 (stores ProcessCameraProvider)
			var stloc1 = onStartScanning.Body.Instructions.First(i => i.OpCode == OpCodes.Stloc_1);
			il.InsertAfter(stloc1, il.Create(OpCodes.Call, logNativeMethod));
			il.InsertAfter(stloc1, il.Create(OpCodes.Ldstr, "OnStartCameraScanning:gotProvider"));
			il.InsertAfter(stloc1, il.Create(OpCodes.Ldarg_0));
			il.InsertAfter(stloc1, il.Create(OpCodes.Stfld, fCameraProvider));
			il.InsertAfter(stloc1, il.Create(OpCodes.Ldloc_1));
			il.InsertAfter(stloc1, il.Create(OpCodes.Ldarg_0));
		}

		// 5. Patch BindCameraToLifecycle: check _disposed || _isPaused, safe Platform.CurrentActivity is MainActivity, 2 use cases in mini mode, relayout scheduling, _lifecycleObserver tracking, Application.Context Toast guarded by !_disposed + full LogNative & WriteNativeEx
		var bindCam = previewType.Methods.First(m => m.Name == "BindCameraToLifecycle");
		{
			WidenBranches(bindCam.Body);
			var il = bindCam.Body.GetILProcessor();
			var tryStart = bindCam.Body.ExceptionHandlers[0].TryStart;
			var leaveTarget = bindCam.Body.ExceptionHandlers[0].HandlerEnd;

			// Replace: ldarg.0; call View::get_Context(); castclass MainActivity
			// With:    call Platform::get_CurrentActivity(); isinst MainActivity; dup; brtrue ok; pop; LogNative(mainActNull); leave leaveTarget
			var castMainAct = bindCam.Body.Instructions.First(i => i.OpCode == OpCodes.Castclass && i.Operand is TypeReference tr && tr.Name == "MainActivity");
			var callGetCtx = castMainAct.Previous;
			var ldarg0ForCtx = callGetCtx.Previous;
			var stloc0AfterCast = castMainAct.Next;
			il.Remove(ldarg0ForCtx);
			il.Replace(callGetCtx, il.Create(OpCodes.Call, getCurrentActivityMethod));
			var isInstMain = il.Create(OpCodes.Isinst, mainActivityType);
			il.Replace(castMainAct, isInstMain);
			il.InsertBefore(stloc0AfterCast, il.Create(OpCodes.Dup));
			il.InsertBefore(stloc0AfterCast, il.Create(OpCodes.Brtrue, stloc0AfterCast));
			il.InsertBefore(stloc0AfterCast, il.Create(OpCodes.Pop));
			il.InsertBefore(stloc0AfterCast, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(stloc0AfterCast, il.Create(OpCodes.Ldstr, "BindCamera:mainActNull"));
			il.InsertBefore(stloc0AfterCast, il.Create(OpCodes.Call, logNativeMethod));
			il.InsertBefore(stloc0AfterCast, il.Create(OpCodes.Leave, leaveTarget));

			// LogNative("BindCamera:enter") and check _disposed || _isPaused at start of try
			var firstOrigTry = tryStart;
			var iEnterLog = il.Create(OpCodes.Ldarg_0);
			var iCheckDisp = il.Create(OpCodes.Ldarg_0);
			var iCheckPaused = il.Create(OpCodes.Ldarg_0);
			var iSkipLog = il.Create(OpCodes.Ldarg_0);
			il.InsertBefore(firstOrigTry, iEnterLog);
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Ldstr, "BindCamera:enter"));
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Call, logNativeMethod));
			il.InsertBefore(firstOrigTry, iCheckDisp);
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Ldfld, fDisposed));
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Brfalse, iCheckPaused));
			il.InsertBefore(firstOrigTry, iSkipLog);
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Ldstr, "BindCamera:skip"));
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Call, logNativeMethod));
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Leave, leaveTarget));
			il.InsertBefore(firstOrigTry, iCheckPaused);
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Ldfld, fIsPaused));
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Brfalse, firstOrigTry));
			il.InsertBefore(firstOrigTry, il.Create(OpCodes.Br, iSkipLog));
			bindCam.Body.ExceptionHandlers[0].TryStart = iEnterLog;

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
			il.InsertBefore(normalBindStart, il.Create(OpCodes.Brtrue, miniBindInstr));
			il.InsertBefore(callBind, il.Create(OpCodes.Br, storeUseCasesInstr));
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

			// Schedule ForceRelayout via cached _relayoutRunnable (0, 150ms, 450ms), log bound, then if _isMiniMode: hide _flashlight and leave
			var setZoomPop = bindCam.Body.Instructions.First(i => i.OpCode == OpCodes.Callvirt && i.Operand is MethodReference mr && mr.Name == "SetLinearZoom").Next;
			var afterPop = setZoomPop.Next;
			var lSkipRelayout = il.Create(OpCodes.Ldarg_0);

			// Reverse order InsertAfter(setZoomPop, ...):
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Leave, leaveTarget));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Callvirt, setVisibilityMethod));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldc_I4_8));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldfld, fFlashlight));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Brfalse, afterPop));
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

			il.InsertAfter(setZoomPop, il.Create(OpCodes.Brfalse, lSkipRelayout));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldfld, fRelayoutRunnable));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldarg_0));

			il.InsertAfter(setZoomPop, il.Create(OpCodes.Call, logNativeMethod));
			il.InsertAfter(setZoomPop, il.Create(OpCodes.Ldstr, "BindCamera:bound"));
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
			il.InsertBefore(ldloc0ForLifecycle, il.Create(OpCodes.Brfalse, ldloc0ForLifecycle));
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

			// In catch block: Diag.WriteNativeEx + guard Toast with !_disposed and use Application.Context (ERR-3)
			var catchStart = bindCam.Body.ExceptionHandlers[0].HandlerStart; // stloc.1
			il.InsertAfter(catchStart, il.Create(OpCodes.Call, diagWriteNativeExMethod));
			il.InsertAfter(catchStart, il.Create(OpCodes.Callvirt, objectToStringMethod));
			il.InsertAfter(catchStart, il.Create(OpCodes.Ldloc_1));
			il.InsertAfter(catchStart, il.Create(OpCodes.Ldstr, "BindCameraToLifecycle exception"));
			il.InsertAfter(catchStart, il.Create(OpCodes.Ldstr, "CamNative"));

			var toastCall = bindCam.Body.Instructions.First(i => i.Operand is MethodReference mr && mr.Name == "MakeText");
			var ldargBeforeToast = bindCam.Body.Instructions.First(i => i.Offset >= bindCam.Body.ExceptionHandlers[0].HandlerStart.Offset && i.OpCode == OpCodes.Ldarg_0 && i.Next != null && i.Next.Operand is MethodReference mr && mr.Name == "get_Context");
			var callCtxInToast = ldargBeforeToast.Next;
			il.Remove(ldargBeforeToast);
			var newCallAppCtx = il.Create(OpCodes.Call, getAppContextMethod);
			il.Replace(callCtxInToast, newCallAppCtx);
			il.InsertBefore(newCallAppCtx, il.Create(OpCodes.Ldarg_0));
			il.InsertBefore(newCallAppCtx, il.Create(OpCodes.Ldfld, fDisposed));
			il.InsertBefore(newCallAppCtx, il.Create(OpCodes.Brfalse, newCallAppCtx));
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
			il.Append(il.Create(OpCodes.Ldstr, "Dispose:enter"));
			il.Append(il.Create(OpCodes.Call, logNativeMethod));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldc_I4_1));
			il.Append(il.Create(OpCodes.Stfld, fDisposed));

			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldc_I4_1));
			il.Append(il.Create(OpCodes.Stfld, fIsPaused));

			// try { if (_previewView != null && _childAddedHandler != null) { _previewView.ChildViewAdded -= _childAddedHandler; _childAddedHandler = null; } } catch {}
			var tryChildStart = il.Create(OpCodes.Ldarg_0);
			var afterTryChild = il.Create(OpCodes.Ldarg_0);
			var lEndTryChild = il.Create(OpCodes.Leave, afterTryChild);
			var tryChildCatch = il.Create(OpCodes.Pop);
			il.Append(tryChildStart);
			il.Append(il.Create(OpCodes.Ldfld, fPreviewView));
			il.Append(il.Create(OpCodes.Brfalse, lEndTryChild));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fChildAddedHandler));
			il.Append(il.Create(OpCodes.Brfalse, lEndTryChild));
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
			il.Append(il.Create(OpCodes.Leave, afterTryChild));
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
			var lEndTryCb = il.Create(OpCodes.Leave, afterTryCb);
			var tryCbCatch = il.Create(OpCodes.Pop);
			il.Append(tryCbStart);
			il.Append(il.Create(OpCodes.Ldfld, fRelayoutRunnable));
			il.Append(il.Create(OpCodes.Brfalse, lEndTryCb));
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
			il.Append(il.Create(OpCodes.Leave, afterTryCb));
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
			var lEndTryObs = il.Create(OpCodes.Leave, afterTryObs);
			var tryObsCatch = il.Create(OpCodes.Pop);
			il.Append(tryObsStart);
			il.Append(il.Create(OpCodes.Ldfld, fLifecycleObserver));
			il.Append(il.Create(OpCodes.Brfalse, lEndTryObs));
			il.Append(il.Create(OpCodes.Call, getCurrentActivityMethod));
			il.Append(il.Create(OpCodes.Isinst, componentActivityRef));
			il.Append(il.Create(OpCodes.Stloc_0));
			il.Append(il.Create(OpCodes.Ldloc_0));
			il.Append(il.Create(OpCodes.Brfalse, lClearObsNull));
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
			il.Append(il.Create(OpCodes.Leave, afterTryObs));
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
			var lNoTorch = il.Create(OpCodes.Leave, afterTry1);
			var try1End = il.Create(OpCodes.Pop);

			il.Append(try1Start);
			il.Append(il.Create(OpCodes.Ldfld, fCamera));
			il.Append(il.Create(OpCodes.Brfalse, lNoTorch));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fCamera));
			il.Append(il.Create(OpCodes.Callvirt, getCamInfo));
			il.Append(il.Create(OpCodes.Callvirt, getHasFlash));
			il.Append(il.Create(OpCodes.Brfalse, lNoTorch));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fCamera));
			il.Append(il.Create(OpCodes.Callvirt, getCamControl));
			il.Append(il.Create(OpCodes.Ldc_I4_0));
			il.Append(il.Create(OpCodes.Callvirt, enableTorch));
			il.Append(il.Create(OpCodes.Pop));
			il.Append(lNoTorch);
			il.Append(try1End);
			il.Append(il.Create(OpCodes.Leave, afterTry1));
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
			var lEndTry2 = il.Create(OpCodes.Leave, afterTry2);
			var try2End = il.Create(OpCodes.Pop);

			il.Append(try2Start);
			il.Append(il.Create(OpCodes.Ldfld, fCameraProvider));
			il.Append(il.Create(OpCodes.Brfalse, lEndTry2));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fBoundUseCases));
			il.Append(il.Create(OpCodes.Brfalse, lEndTry2));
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
			il.Append(il.Create(OpCodes.Leave, afterTry2));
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
			var lEndTry3 = il.Create(OpCodes.Leave, afterTry3);
			var try3End = il.Create(OpCodes.Pop);

			il.Append(try3Start);
			il.Append(il.Create(OpCodes.Ldfld, fCameraExecutor));
			il.Append(il.Create(OpCodes.Brfalse, lEndTry3));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldfld, fCameraExecutor));
			il.Append(il.Create(OpCodes.Callvirt, shutdownMethod));
			il.Append(il.Create(OpCodes.Ldarg_0));
			il.Append(il.Create(OpCodes.Ldnull));
			il.Append(il.Create(OpCodes.Stfld, fCameraExecutor));
			il.Append(lEndTry3);
			il.Append(try3End);
			il.Append(il.Create(OpCodes.Leave, afterTry3));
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

		// 9. Patch QrCodePreviewRenderer: EnsureDiagHook, RegisterNativeView, logging + OnElementPropertyChanged
		{
			var xfPlatformAsm = resolver.Resolve(AssemblyNameReference.Parse("Xamarin.Forms.Platform.Android"));
			var viewRendererGeneric = xfPlatformAsm.MainModule.Types.First(t => t.FullName == "Xamarin.Forms.Platform.Android.ViewRenderer`2");
			var xfQrPreviewTypeRef = mod.ImportReference(coreMod.Types.First(t => t.FullName == "TransportMobileClient.Views.QrCodePreview"));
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

			var xfQrTypeDef = coreMod.Types.First(t => t.FullName == "TransportMobileClient.Views.QrCodePreview");
			var xfGetTopText = ImportCoreMethod(mod, xfQrTypeDef.Methods.First(m => m.Name == "get_TopText"));
			var xfGetBottomText = ImportCoreMethod(mod, xfQrTypeDef.Methods.First(m => m.Name == "get_BottomText"));
			var androidSetTopText = previewType.Methods.First(m => m.Name == "set_TopText");

			// Add EnsureDiagHook() on QrCodePreviewRenderer
			var ensureHookMethod = new MethodDefinition("EnsureDiagHook", MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.HideBySig, mod.TypeSystem.Void);
			{
				var il = ensureHookMethod.Body.GetILProcessor();
				var lRet = il.Create(OpCodes.Ret);
				il.Append(il.Create(OpCodes.Call, diagGetFormatterMethod));
				il.Append(il.Create(OpCodes.Brtrue, lRet));
				il.Append(il.Create(OpCodes.Ldnull));
				il.Append(il.Create(OpCodes.Ldftn, dumpObjectMethod));
				il.Append(il.Create(OpCodes.Newobj, diagFmtDelegateCtor));
				il.Append(il.Create(OpCodes.Call, diagSetFormatterMethod));
				il.Append(lRet);
			}
			rendererType.Methods.Add(ensureHookMethod);

			// Patch OnElementChanged to log Diag.WriteObj
			{
				WidenBranches(onElemChangedOrig.Body);
				var il = onElemChangedOrig.Body.GetILProcessor();
				var ret = onElemChangedOrig.Body.Instructions.Last();
				il.InsertBefore(ret, il.Create(OpCodes.Ldstr, "Renderer"));
				il.InsertBefore(ret, il.Create(OpCodes.Ldstr, "OnElementChanged"));
				il.InsertBefore(ret, il.Create(OpCodes.Ldarg_0));
				il.InsertBefore(ret, il.Create(OpCodes.Call, getControlMethod));
				il.InsertBefore(ret, il.Create(OpCodes.Call, diagWriteObjMethod));
			}

			// Patch BindNativeControl to call EnsureDiagHook, RegisterNativeView(xamarinControl, androidControl), and WriteObj
			var bindNativeControlMethod = rendererType.Methods.First(m => m.Name == "BindNativeControl");
			{
				WidenBranches(bindNativeControlMethod.Body);
				var il = bindNativeControlMethod.Body.GetILProcessor();
				var first = bindNativeControlMethod.Body.Instructions.First();
				il.InsertBefore(first, il.Create(OpCodes.Call, ensureHookMethod));
				il.InsertBefore(first, il.Create(OpCodes.Ldarg_1));
				il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
				il.InsertBefore(first, il.Create(OpCodes.Call, diagRegisterNativeViewMethod));
				il.InsertBefore(first, il.Create(OpCodes.Ldstr, "Renderer"));
				il.InsertBefore(first, il.Create(OpCodes.Ldstr, "BindNativeControl"));
				il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
				il.InsertBefore(first, il.Create(OpCodes.Call, diagWriteObjMethod));
			}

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
				il.Append(il.Create(OpCodes.Brfalse, lRet));

				il.Append(il.Create(OpCodes.Ldarg_0));
				il.Append(il.Create(OpCodes.Call, getElementMethod));
				il.Append(il.Create(OpCodes.Brfalse, lRet));

				// if (e.PropertyName == "BottomText") Control.BottomText = Element.BottomText;
				il.Append(il.Create(OpCodes.Ldarg_2));
				il.Append(il.Create(OpCodes.Callvirt, getPropertyNameMethod));
				il.Append(il.Create(OpCodes.Ldstr, "BottomText"));
				il.Append(il.Create(OpCodes.Call, stringOpEqMethod));
				il.Append(il.Create(OpCodes.Brfalse, lCheckTop));

				il.Append(il.Create(OpCodes.Ldstr, "Renderer"));
				il.Append(il.Create(OpCodes.Ldstr, "Forward BottomText="));
				il.Append(il.Create(OpCodes.Ldarg_0));
				il.Append(il.Create(OpCodes.Call, getElementMethod));
				il.Append(il.Create(OpCodes.Callvirt, xfGetBottomText));
				il.Append(il.Create(OpCodes.Call, stringConcat2Method));
				il.Append(il.Create(OpCodes.Call, diagWriteNativeMethod));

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
				il.Append(il.Create(OpCodes.Brfalse, lRet));

				il.Append(il.Create(OpCodes.Ldstr, "Renderer"));
				il.Append(il.Create(OpCodes.Ldstr, "Forward TopText="));
				il.Append(il.Create(OpCodes.Ldarg_0));
				il.Append(il.Create(OpCodes.Call, getElementMethod));
				il.Append(il.Create(OpCodes.Callvirt, xfGetTopText));
				il.Append(il.Create(OpCodes.Call, stringConcat2Method));
				il.Append(il.Create(OpCodes.Call, diagWriteNativeMethod));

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

		// 10. Patch MainActivity: camera warmup (ProcessCameraProvider.GetInstance in OnCreate before Forms.Init) + Diag logging
		{
			var fWarmupFuture = new FieldDefinition("_warmupFuture", FieldAttributes.Private | FieldAttributes.Static, listenableFutureRef);
			mainActivityType.Fields.Add(fWarmupFuture);

			// private static void OnWarmupCameraReady()
			var onWarmupReadyMethod = new MethodDefinition("OnWarmupCameraReady", MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.HideBySig, mod.TypeSystem.Void);
			{
				onWarmupReadyMethod.Body.InitLocals = true;
				var vFuture = new VariableDefinition(listenableFutureRef); // 0
				var vObj = new VariableDefinition(objectTypeRef);          // 1
				var vProv = new VariableDefinition(mod.ImportReference(processCameraProviderType)); // 2
				var vBack = new VariableDefinition(mod.TypeSystem.Boolean); // 3
				var vFront = new VariableDefinition(mod.TypeSystem.Boolean);// 4
				var vEx = new VariableDefinition(exceptionTypeRef);         // 5
				onWarmupReadyMethod.Body.Variables.Add(vFuture);
				onWarmupReadyMethod.Body.Variables.Add(vObj);
				onWarmupReadyMethod.Body.Variables.Add(vProv);
				onWarmupReadyMethod.Body.Variables.Add(vBack);
				onWarmupReadyMethod.Body.Variables.Add(vFront);
				onWarmupReadyMethod.Body.Variables.Add(vEx);

				var il = onWarmupReadyMethod.Body.GetILProcessor();
				var lTryStart = il.Create(OpCodes.Ldsfld, fWarmupFuture);
				var lRet = il.Create(OpCodes.Ret);
				var lEndTry = il.Create(OpCodes.Leave, lRet);
				var lCatch = il.Create(OpCodes.Stloc, vEx);

				il.Append(lTryStart);
				il.Append(il.Create(OpCodes.Stloc_0));
				il.Append(il.Create(OpCodes.Ldloc_0));
				il.Append(il.Create(OpCodes.Brfalse, lEndTry));

				il.Append(il.Create(OpCodes.Ldloc_0));
				il.Append(il.Create(OpCodes.Callvirt, iFutureGetMethod));
				il.Append(il.Create(OpCodes.Stloc_1));
				il.Append(il.Create(OpCodes.Ldloc_1));
				il.Append(il.Create(OpCodes.Isinst, mod.ImportReference(processCameraProviderType)));
				il.Append(il.Create(OpCodes.Stloc_2));
				il.Append(il.Create(OpCodes.Ldloc_2));
				il.Append(il.Create(OpCodes.Brfalse, lEndTry));

				il.Append(il.Create(OpCodes.Ldloc_2));
				il.Append(il.Create(OpCodes.Call, getDefaultBackCamMethod));
				il.Append(il.Create(OpCodes.Callvirt, hasCameraMethod));
				il.Append(il.Create(OpCodes.Stloc_3));

				il.Append(il.Create(OpCodes.Ldloc_2));
				il.Append(il.Create(OpCodes.Call, getDefaultFrontCamMethod));
				il.Append(il.Create(OpCodes.Callvirt, hasCameraMethod));
				il.Append(il.Create(OpCodes.Stloc, vFront));

				il.Append(il.Create(OpCodes.Ldloc_3));
				il.Append(il.Create(OpCodes.Ldloc, vFront));
				il.Append(il.Create(OpCodes.Ldnull));
				il.Append(il.Create(OpCodes.Call, diagWarmupEndMethod));
				il.Append(lEndTry);

				il.Append(lCatch);
				il.Append(il.Create(OpCodes.Ldc_I4_0));
				il.Append(il.Create(OpCodes.Ldc_I4_0));
				il.Append(il.Create(OpCodes.Ldloc, vEx));
				il.Append(il.Create(OpCodes.Callvirt, objectToStringMethod));
				il.Append(il.Create(OpCodes.Call, diagWarmupEndMethod));
				il.Append(il.Create(OpCodes.Leave, lRet));

				onWarmupReadyMethod.Body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Catch)
				{
					CatchType = exceptionTypeRef,
					TryStart = lTryStart,
					TryEnd = lCatch,
					HandlerStart = lCatch,
					HandlerEnd = lRet
				});

				il.Append(lRet);
			}
			mainActivityType.Methods.Add(onWarmupReadyMethod);

			// private static void WarmupCamera()
			var warmupCameraMethod = new MethodDefinition("WarmupCamera", MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.HideBySig, mod.TypeSystem.Void);
			{
				warmupCameraMethod.Body.InitLocals = true;
				var vCtx = new VariableDefinition(contextRef);         // 0
				var vFut = new VariableDefinition(listenableFutureRef);// 1
				var vEx = new VariableDefinition(exceptionTypeRef);    // 2
				warmupCameraMethod.Body.Variables.Add(vCtx);
				warmupCameraMethod.Body.Variables.Add(vFut);
				warmupCameraMethod.Body.Variables.Add(vEx);

				var il = warmupCameraMethod.Body.GetILProcessor();
				var lTryStart = il.Create(OpCodes.Call, diagWarmupStartMethod);
				var lRet = il.Create(OpCodes.Ret);
				var lEndTry = il.Create(OpCodes.Leave, lRet);
				var lCatch = il.Create(OpCodes.Stloc_2);

				il.Append(lTryStart);
				il.Append(il.Create(OpCodes.Call, getAppContextMethod));
				il.Append(il.Create(OpCodes.Stloc_0));
				il.Append(il.Create(OpCodes.Ldloc_0));
				il.Append(il.Create(OpCodes.Call, cameraProviderGetInstanceMethod));
				il.Append(il.Create(OpCodes.Stloc_1));
				il.Append(il.Create(OpCodes.Ldloc_1));
				il.Append(il.Create(OpCodes.Stsfld, fWarmupFuture));
				il.Append(il.Create(OpCodes.Ldloc_1));
				il.Append(il.Create(OpCodes.Ldnull));
				il.Append(il.Create(OpCodes.Ldftn, onWarmupReadyMethod));
				il.Append(il.Create(OpCodes.Newobj, actionCtor));
				il.Append(il.Create(OpCodes.Newobj, runnableCtor));
				il.Append(il.Create(OpCodes.Ldloc_0));
				il.Append(il.Create(OpCodes.Call, contextCompatGetMainExecutorMethod));
				il.Append(il.Create(OpCodes.Callvirt, listenableFutureAddListenerMethod));
				il.Append(lEndTry);

				il.Append(lCatch);
				il.Append(il.Create(OpCodes.Ldstr, "Warmup"));
				il.Append(il.Create(OpCodes.Ldstr, "WarmupCamera failed"));
				il.Append(il.Create(OpCodes.Ldloc_2));
				il.Append(il.Create(OpCodes.Callvirt, objectToStringMethod));
				il.Append(il.Create(OpCodes.Call, diagWriteNativeExMethod));
				il.Append(il.Create(OpCodes.Leave, lRet));

				warmupCameraMethod.Body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Catch)
				{
					CatchType = exceptionTypeRef,
					TryStart = lTryStart,
					TryEnd = lCatch,
					HandlerStart = lCatch,
					HandlerEnd = lRet
				});

				il.Append(lRet);
			}
			mainActivityType.Methods.Add(warmupCameraMethod);

			// Inject step diagnostics, WarmupCamera after CachedImageRenderer.InitImageViewHandler, and inner fatal logger in MainActivity.OnCreate
			var mainOnCreate = mainActivityType.Methods.First(m => m.Name == "OnCreate");
			WidenBranches(mainOnCreate.Body);
			mainOnCreate.Body.InitLocals = true;
			if (mainOnCreate.Body.MaxStackSize < 4)
				mainOnCreate.Body.MaxStackSize = 4;

			var ilMc = mainOnCreate.Body.GetILProcessor();

			var platInitCall = mainOnCreate.Body.Instructions
				.First(i => i.Operand is MethodReference mr && mr.Name == "Init" && mr.DeclaringType.FullName == "Xamarin.Essentials.Platform" && mr.Parameters.Count == 2);
			ilMc.InsertAfter(platInitCall, ilMc.Create(OpCodes.Call, diagWriteObjMethod));
			ilMc.InsertAfter(platInitCall, ilMc.Create(OpCodes.Ldarg_0));
			ilMc.InsertAfter(platInitCall, ilMc.Create(OpCodes.Ldstr, "OnCreate:PlatformReady"));
			ilMc.InsertAfter(platInitCall, ilMc.Create(OpCodes.Ldstr, "MainActivity"));

			var zxingInitCall = mainOnCreate.Body.Instructions
				.First(i => i.Operand is MethodReference mr && mr.Name == "Initialize" && mr.DeclaringType.FullName == "ZXing.Mobile.MobileBarcodeScanner");
			ilMc.InsertAfter(zxingInitCall, ilMc.Create(OpCodes.Call, diagWriteNativeMethod));
			ilMc.InsertAfter(zxingInitCall, ilMc.Create(OpCodes.Ldstr, "OnCreate:afterZxing"));
			ilMc.InsertAfter(zxingInitCall, ilMc.Create(OpCodes.Ldstr, "MainActivity"));

			var formsInitCall = mainOnCreate.Body.Instructions
				.First(i => i.Operand is MethodReference mr && mr.Name == "Init" && mr.DeclaringType.FullName == "Xamarin.Forms.Forms");
			ilMc.InsertAfter(formsInitCall, ilMc.Create(OpCodes.Call, diagWriteNativeMethod));
			ilMc.InsertAfter(formsInitCall, ilMc.Create(OpCodes.Ldstr, "OnCreate:afterFormsInit"));
			ilMc.InsertAfter(formsInitCall, ilMc.Create(OpCodes.Ldstr, "MainActivity"));

			var cachedImgCall = mainOnCreate.Body.Instructions
				.First(i => i.Operand is MethodReference mr && mr.Name == "InitImageViewHandler" && mr.DeclaringType.FullName == "FFImageLoading.Forms.Platform.CachedImageRenderer");
			ilMc.InsertAfter(cachedImgCall, ilMc.Create(OpCodes.Call, diagWriteNativeMethod));
			ilMc.InsertAfter(cachedImgCall, ilMc.Create(OpCodes.Ldstr, "OnCreate:afterWarmup"));
			ilMc.InsertAfter(cachedImgCall, ilMc.Create(OpCodes.Ldstr, "MainActivity"));
			ilMc.InsertAfter(cachedImgCall, ilMc.Create(OpCodes.Call, warmupCameraMethod));
			ilMc.InsertAfter(cachedImgCall, ilMc.Create(OpCodes.Call, diagWriteNativeMethod));
			ilMc.InsertAfter(cachedImgCall, ilMc.Create(OpCodes.Ldstr, "OnCreate:afterCachedImg"));
			ilMc.InsertAfter(cachedImgCall, ilMc.Create(OpCodes.Ldstr, "MainActivity"));

			var appStfld = mainOnCreate.Body.Instructions
				.First(i => i.OpCode == OpCodes.Stfld && i.Operand is FieldReference fr && fr.Name == "_app");
			ilMc.InsertAfter(appStfld, ilMc.Create(OpCodes.Call, diagWriteNativeMethod));
			ilMc.InsertAfter(appStfld, ilMc.Create(OpCodes.Ldstr, "OnCreate:afterNewApp"));
			ilMc.InsertAfter(appStfld, ilMc.Create(OpCodes.Ldstr, "MainActivity"));

			// Inner try/catch so any exception inside OnCreate (Forms.Init, WarmupCamera, new App, LoadApplication) logs to _log before unwinding
			var fMainLog = mainActivityType.Fields.First(f => f.Name == "_log");
			var nlogAsm = resolver.Resolve(AssemblyNameReference.Parse("NLog"));
			var nlogILoggerType = nlogAsm.MainModule.Types.First(t => t.FullName == "NLog.ILogger");
			var iLoggerErrorStrMethod = ImportCoreMethod(mod, nlogILoggerType.Methods.First(m => m.Name == "Error" && m.Parameters.Count == 1 && m.Parameters[0].ParameterType.MetadataType == MetadataType.String));
			var vFatalEx = new VariableDefinition(exceptionTypeRef);
			mainOnCreate.Body.Variables.Add(vFatalEx);

			var outerEh = mainOnCreate.Body.ExceptionHandlers[0];
			var outerLeave = outerEh.TryEnd.Previous;
			if (outerLeave.OpCode != OpCodes.Leave && outerLeave.OpCode != OpCodes.Leave_S)
				throw new InvalidOperationException("Unexpected instruction before outer OnCreate finally: " + outerLeave.OpCode);

			var leaveInner = ilMc.Create(OpCodes.Leave, outerLeave);
			var catchStart = ilMc.Create(OpCodes.Stloc, vFatalEx);
			var lSkipLog = ilMc.Create(OpCodes.Rethrow);
			ilMc.InsertBefore(outerLeave, leaveInner);
			ilMc.InsertBefore(outerLeave, catchStart);
			ilMc.InsertBefore(outerLeave, ilMc.Create(OpCodes.Ldarg_0));
			ilMc.InsertBefore(outerLeave, ilMc.Create(OpCodes.Ldfld, fMainLog));
			ilMc.InsertBefore(outerLeave, ilMc.Create(OpCodes.Brfalse, lSkipLog));
			ilMc.InsertBefore(outerLeave, ilMc.Create(OpCodes.Ldarg_0));
			ilMc.InsertBefore(outerLeave, ilMc.Create(OpCodes.Ldfld, fMainLog));
			ilMc.InsertBefore(outerLeave, ilMc.Create(OpCodes.Ldstr, "OnCreate FATAL: "));
			ilMc.InsertBefore(outerLeave, ilMc.Create(OpCodes.Ldloc, vFatalEx));
			ilMc.InsertBefore(outerLeave, ilMc.Create(OpCodes.Callvirt, objectToStringMethod));
			ilMc.InsertBefore(outerLeave, ilMc.Create(OpCodes.Call, stringConcat2Method));
			ilMc.InsertBefore(outerLeave, ilMc.Create(OpCodes.Callvirt, iLoggerErrorStrMethod));
			ilMc.InsertBefore(outerLeave, lSkipLog);

			mainOnCreate.Body.ExceptionHandlers.Insert(0, new ExceptionHandler(ExceptionHandlerType.Catch)
			{
				CatchType = exceptionTypeRef,
				TryStart = outerEh.TryStart,
				TryEnd = catchStart,
				HandlerStart = catchStart,
				HandlerEnd = outerLeave
			});
		}

		var badNetstd = mod.AssemblyReferences.FirstOrDefault(a => a.Name == "netstandard");
		if (badNetstd != null)
		{
			foreach (var tr in mod.GetTypeReferences())
				if (tr.Scope?.Name == "netstandard") Console.Error.WriteLine("TR: " + tr.FullName);
			foreach (var m in mod.Types.SelectMany(t => t.Methods).Where(m => m.HasBody))
				foreach (var ins in m.Body.Instructions)
					if (ins.Operand is MethodReference mr)
					{
						if (mr.DeclaringType?.Scope?.Name == "netstandard" || mr.ReturnType?.Scope?.Name == "netstandard" || mr.Parameters.Any(p => p.ParameterType?.Scope?.Name == "netstandard"))
							Console.Error.WriteLine($"IN {m.FullName}: {mr.FullName} (decl={mr.DeclaringType?.Scope?.Name}, ret={mr.ReturnType?.Scope?.Name}, params={string.Join(",", mr.Parameters.Select(p => p.ParameterType.Scope?.Name))})");
					}
			throw new InvalidOperationException("Patched Android DLL unexpectedly references netstandard: " + badNetstd.FullName);
		}

		asm.Write(outputDll);

		// Post-write verification of persisted PE/IL
		var verifyResolver = new DefaultAssemblyResolver();
		if (File.Exists(builtCoreDll))
			verifyResolver.AddSearchDirectory(Path.GetDirectoryName(builtCoreDll)!);
		verifyResolver.AddSearchDirectory(dllsDir);
		using var vAsm = AssemblyDefinition.ReadAssembly(outputDll, new ReaderParameters { AssemblyResolver = verifyResolver });
		var vMod = vAsm.MainModule;
		if (vMod.AssemblyReferences.Any(a => a.Name == "netstandard"))
			throw new InvalidOperationException("Post-write verify failed: netstandard ref in output");

		int unresolvedTypes = 0, unresolvedMembers = 0, brokenBranches = 0, badEhs = 0;
		foreach (var tr in vMod.GetTypeReferences())
			if (tr.Resolve() == null) { Console.Error.WriteLine("UNRESOLVED TYPE: " + tr.FullName); unresolvedTypes++; }
		foreach (var mr in vMod.GetMemberReferences())
		{
			if (mr.DeclaringType is ArrayType) continue;
			if (mr.Resolve() == null) { Console.Error.WriteLine("UNRESOLVED MEMBER: " + mr.FullName); unresolvedMembers++; }
		}
		foreach (var m in vMod.Types.SelectMany(t => t.Methods).Concat(vMod.Types.SelectMany(t => t.NestedTypes).SelectMany(t => t.Methods)).Where(m => m.HasBody))
		{
			var instrs = new System.Collections.Generic.HashSet<Instruction>(m.Body.Instructions);
			foreach (var ins in m.Body.Instructions)
			{
				if (ins.Operand is Instruction target && !instrs.Contains(target))
				{
					Console.Error.WriteLine($"BROKEN BRANCH in {m.FullName} at IL_{ins.Offset:x4}");
					brokenBranches++;
				}
				else if (ins.Operand is Instruction[] targets && targets.Any(t => !instrs.Contains(t)))
				{
					Console.Error.WriteLine($"BROKEN SWITCH in {m.FullName} at IL_{ins.Offset:x4}");
					brokenBranches++;
				}
			}
			foreach (var eh in m.Body.ExceptionHandlers)
			{
				if (!instrs.Contains(eh.TryStart) || (eh.TryEnd != null && !instrs.Contains(eh.TryEnd)) || !instrs.Contains(eh.HandlerStart) || (eh.HandlerEnd != null && !instrs.Contains(eh.HandlerEnd)) || eh.TryStart.Offset >= (eh.TryEnd?.Offset ?? int.MaxValue) || eh.HandlerStart.Offset >= (eh.HandlerEnd?.Offset ?? int.MaxValue))
				{
					Console.Error.WriteLine($"BAD EH in {m.FullName}");
					badEhs++;
				}
			}
		}
		Console.WriteLine($"Verified {outputDll}: unresolvedTypes={unresolvedTypes}, unresolvedMembers={unresolvedMembers}, brokenBranches={brokenBranches}, badEhs={badEhs}");
		if (unresolvedTypes > 0 || unresolvedMembers > 0 || brokenBranches > 0 || badEhs > 0)
			throw new InvalidOperationException("Post-write IL/reference verification failed");
		Console.WriteLine("Patched successfully: " + outputDll);
	}
}
