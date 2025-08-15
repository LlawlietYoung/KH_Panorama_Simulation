// 定义层级索引（0-31，对应32个可能的层级）
public enum PropertyLayer
{
    Default = 0,    // 标题
    Size,     // 尺寸
    ImageSelect_ForClick,      // 单机交互选择图片层


    TriggerResult,             //触发结果
    
    TextConfig,                //文字模组

    //加载模组
    ImageSelect,               // 图片选择
    ImageInteraction,          // 图片交互设置

    VideoSelect,               //视频选择
    AnswerChoice,              //选择题
    AnswerResult,              //选择题结果反馈

    ImageSelect_fordragitem,   // 单机交互选择图片层
    config_fordrag,            //拖拽控件配置
    //public const int ImageSelect_ForClick = 3;       // 单机交互选择图片层
    // ... 最多可定义到31
}
public static class PropertyLayerMaskUtility
{
    // 创建一个空掩码（不包含任何层级）
    public static int CreateEmptyMask()
    {
        return 0;
    }

    // 从层级索引创建掩码（只包含单个层级）
    public static int CreateSingleLayerMask(int layerIndex)
    {
        // 确保层级索引在0-31范围内
        if (layerIndex < 0 || layerIndex > 31)
        {
            throw new System.ArgumentOutOfRangeException("层级索引必须在0-31之间");
        }
        // 左移运算：1 << n 表示 2^n，即第n位为1
        return 1 << layerIndex;
    }

    // 向掩码中添加一个层级
    public static int AddLayer(int mask, int layerIndex)
    {
        // 按位或：保留原有位，同时将目标位置为1
        return mask | CreateSingleLayerMask(layerIndex);
    }

    // 从掩码中移除一个层级
    public static int RemoveLayer(int mask, int layerIndex)
    {
        // 按位与 + 取反：保留原有位，同时将目标位置为0
        return mask & ~CreateSingleLayerMask(layerIndex);
    }

    // 检查掩码是否包含某个层级
    public static bool ContainsLayer(int mask, int layerIndex)
    {
        // 按位与：如果结果非0，说明目标位为1（包含该层级）
        return (mask & CreateSingleLayerMask(layerIndex)) != 0;
    }

    // 从多个层级索引创建掩码（包含所有指定层级）
    public static int CreateMultiLayerMask(params int[] layerIndices)
    {
        int mask = 0;
        foreach (int index in layerIndices)
        {
            mask = AddLayer(mask, index);
        }
        return mask;
    }
}