using System;

public class clsSolutionComponents
{
    public clsSolutionComponents()
    {

    }

    public static void SetGenericFormStyle(Form form)
    {

        form.MinimizeBox = false;
        form.MaximizeBox = false;
        form.FormBorderStyle = FormBorderStyle.FixedSingle;
        form.StartPosition = FormStartPosition.CenterScreen;
    }
}
}
