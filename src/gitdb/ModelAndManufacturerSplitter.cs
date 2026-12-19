using System;

namespace GitDB
{
    /// <summary>
    /// Normalises a model field (that may or may not be prefixed with a manufacturer) into
    /// a manufacturer + model string and a model-only string.
    /// </summary>
    static class ModelAndManufacturerSplitter
    {
        /// <summary>
        /// An enumeration of the analysis of the model field.
        /// </summary>
        public enum ModelAnalysis
        {
            Missing,

            ManufacturerAndModel,

            JustModel,
        }

        /// <summary>
        /// Splits the model passed across into two strings - one that prefixes the model with
        /// the manufacturer and one that is the model on its own.
        /// </summary>
        /// <param name="manufacturer"></param>
        /// <param name="model"></param>
        /// <param name="modelWithManufacturer"></param>
        /// <param name="modelWithoutManufacturer"></param>
        /// <returns></returns>
        public static ModelAnalysis SplitManufacturerAndModel(string manufacturer, string model, out string modelWithManufacturer, out string modelWithoutManufacturer)
        {
            var result = ModelAnalysis.Missing;

            if(String.IsNullOrWhiteSpace(manufacturer) || String.IsNullOrWhiteSpace(model)) {
                modelWithManufacturer = model ?? "";
                modelWithoutManufacturer = model ?? "";
            } else {
                var modelStartsWithManufacturer = false;
                var stringsDifferAtIdx = -1;
                for(var idx = 0;idx < model.Length;++idx) {
                    if(manufacturer.Length == idx) {
                        stringsDifferAtIdx = idx;
                        modelStartsWithManufacturer = modelStartsWithManufacturer || idx > 0;
                        break;
                    } else {
                        var modelCh = Char.ToLower(model[idx]);
                        if(Char.ToLower(manufacturer[idx]) != modelCh) {
                            stringsDifferAtIdx = idx;
                            break;
                        } else if(modelCh == ' ') {
                            modelStartsWithManufacturer = true;
                        }
                    }
                }

                if(!modelStartsWithManufacturer) {
                    modelWithManufacturer = $"{manufacturer} {model}";
                    modelWithoutManufacturer = model;
                    result = ModelAnalysis.JustModel;
                } else {
                    modelWithManufacturer = model;
                    modelWithoutManufacturer = stringsDifferAtIdx == -1
                        ? ""
                        : model.Substring(stringsDifferAtIdx).Trim();
                    result = ModelAnalysis.ManufacturerAndModel;
                }
            }

            return result;
        }
    }
}
