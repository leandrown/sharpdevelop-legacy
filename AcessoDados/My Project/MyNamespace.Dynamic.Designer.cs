using System;
using System.ComponentModel;
using System.Diagnostics;

namespace AcessoDados.My
{
    internal static partial class MyProject
    {
        internal partial class MyForms
        {

            [EditorBrowsable(EditorBrowsableState.Never)]
            public AcessoDados_AcessoDados_MainForm m_AcessoDados_AcessoDados_MainForm;

            public AcessoDados_AcessoDados_MainForm AcessoDados_AcessoDados_MainForm
            {
                [DebuggerHidden]
                get
                {
                    m_AcessoDados_AcessoDados_MainForm = Create__Instance__<AcessoDados_AcessoDados_MainForm>(m_AcessoDados_AcessoDados_MainForm);
                    return m_AcessoDados_AcessoDados_MainForm;
                }
                [DebuggerHidden]
                set
                {
                    if (object.ReferenceEquals(value, m_AcessoDados_AcessoDados_MainForm))
                        return;
                    if (value is not null)
                        throw new ArgumentException("Property can only be set to Nothing");
                    Dispose__Instance__<AcessoDados_AcessoDados_MainForm>(ref m_AcessoDados_AcessoDados_MainForm);
                }
            }


            [EditorBrowsable(EditorBrowsableState.Never)]
            public AcessoDados_MainForm m_AcessoDados_MainForm;

            public AcessoDados_MainForm AcessoDados_MainForm
            {
                [DebuggerHidden]
                get
                {
                    m_AcessoDados_MainForm = Create__Instance__<AcessoDados_MainForm>(m_AcessoDados_MainForm);
                    return m_AcessoDados_MainForm;
                }
                [DebuggerHidden]
                set
                {
                    if (object.ReferenceEquals(value, m_AcessoDados_MainForm))
                        return;
                    if (value is not null)
                        throw new ArgumentException("Property can only be set to Nothing");
                    Dispose__Instance__<AcessoDados_MainForm>(ref m_AcessoDados_MainForm);
                }
            }

        }


    }
}