using System.Collections.Generic;
using System.Linq;

namespace ProphetAR
{
    /// <summary>
    /// When we're selecting an AR object there's UI options that go with it. These are those UI options
    /// </summary>
    public class GE_ShowARObjectSelectionUIOptionsData
    {
        public List<ARObjectSelectionUIOptionData> OptionsData { get; }
        
        public GE_ShowARObjectSelectionUIOptionsData(List<ARObjectSelectionUIOptionData> optionsData)
        {
            OptionsData = optionsData;
        }
        
        public GE_ShowARObjectSelectionUIOptionsData(params ARObjectSelectionUIOptionData[] optionsData)
        {
            OptionsData = optionsData.ToList();
        }
    }
}