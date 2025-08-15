public enum UIEventID
{
    CreateProgram,
    CreateScene,
    RemoveScene,
    SwitchScene,

    SpawnInteractionElement,
    SpawnLoadModule,
    SpawnAnsweringModule,

    //属性相关
    CallPropertyItem,
    OpenPropertyPanel,

    SetElementName,//属性栏输入名字

    ResizeFromProperty,//在属性栏设置尺寸
    ResizeW,
    ResizeH,
    SetPosX,
    SetPosY,
    SetRotate,


    SetTransformByElement,//控件拖动改变位置时向属性面板发送
    SetSizeByElement,//控件拖动改变位置时向属性面板发送
    SetPosByElement,//控件拖动改变位置时向属性面板发送

    CallTriggerSelectPanel,
    CallTriggerSelectPanel_foranswerchoice,

    CallClickConfig,//唤出点击配置面板
    ClickElementConfig,//配置点击交互面板属性

    SelectElement, //选择触发控件
    SelectAnswerResultElement,//选择答题结果触发控件


    SelectVideoFile,//属性栏选择了文件，发送给控件
    CallVideoConfigProperty,//唤出视频设置属性
    VideoConfig,//视频配置

    LoadImageConfig,//属性栏选择了文件，发送给控件

    LoadTextConfig,//关于文字模组

    SwitchViewMode,//切换编辑或者预览模式

    CallTriggerResultProperty,//唤出触发结果面板

    CallTriggerResultProperty_foranswer,//唤出答题模组触发结果面板
    CallAnswerChoice,//唤出选择题配置面板
    AnswerConfig, //选择题配置
    SelectAnswerChoiceBG,//选择选择题背景文件
    AnswerResultSelected,//答题反馈结果




    FixPoint,//控件固定
    DragItemSelected,//可拖动子控件被选择
    SelectDragItemImage,//选择拖动子控件图片
    DragInteractionConfig,
}
