using XRechnung.Validation;

namespace XRechnung;

public static partial class InvoiceExtensions
{
    private readonly static Rule[] Rules =
        [
            //BR
            new BR_1(), new BR_2(), new BR_3(), new BR_4(), new BR_5(), new BR_6(), new BR_7() , new BR_8(), new BR_9(),
            new BR_10(), new BR_11(), new BR_12(), new BR_13(), new BR_14(), new BR_15(), new BR_16(),
            new BR_21(), new BR_22(), new BR_23(), new BR_24(), new BR_25(), new BR_26(), new BR_27(), new BR_28(),
            new BR_33(), new BR_38(),
            new BR_45(), new BR_46(), new BR_47(), new BR_48(), new BR_49(),
            new BR_50(), new BR_54(), new BR_57(),
            new BR_62(), new BR_63(), new BR_64(), new BR_65(),
            //BR_CO
            new BR_CO_3(), new BR_CO_4(), new BR_CO_9(), 
            new BR_CO_10(), new BR_CO_11(), new BR_CO_12(), new BR_CO_13(), new BR_CO_14(), new BR_CO_15(), new BR_CO_16(), new BR_CO_17(), new BR_CO_18(), new BR_CO_19(),
            new BR_CO_25(), new BR_CO_26(),            
            //BR_S
            new BR_S_2(), new BR_S_3(), new BR_S_4(), new BR_S_5(), new BR_S_6(), new BR_S_7(), new BR_S_8(),
            //BR_DE
            new BR_DE_1(), new BR_DE_2(), new BR_DE_3(), new BR_DE_4(), new BR_DE_5(), new BR_DE_6(), new BR_DE_7(), new BR_DE_8(), new BR_DE_9(), new BR_DE_10(), new BR_DE_11(), new BR_DE_15(), new BR_DE_17(), new BR_DE_19(), new BR_DE_23(), new BR_DE_24(), new BR_DE_25(), new BR_DE_26(),
            //BR_DEC
            new BR_DEC_1(), new BR_DEC_2(), new BR_DEC_5(), new BR_DEC_6(), new BR_DEC_9(), new BR_DEC_10(), new BR_DEC_11(), new BR_DEC_12(), new BR_DEC_13(),new BR_DEC_14(), new BR_DEC_15(), new BR_DEC_16(), new BR_DEC_17(), new BR_DEC_18(), new BR_DEC_23(),
        ];

    extension(Invoice invoice)
    {
        public void Validate()
        {
            List<(bool, Rule)> ruleState = new List<(bool, Rule)>();

            List<Rule> failedRules = new List<Rule>();

            foreach (Rule rule in Rules)
            {
                bool result = rule.Validate(invoice);

                ruleState.Add((result, rule));

                if (result == false)
                {
                    failedRules.Add(rule);
                }
            }

            if (failedRules.Count != 0)
            {
                throw new Exception($"Failed validation rules: {failedRules.Count}");
            }
        }
    }
}
