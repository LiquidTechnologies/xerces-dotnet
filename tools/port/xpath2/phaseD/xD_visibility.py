"""Members Java widens in a subclass (protected -> public): C# cannot change the accessibility of an
override, so the base member is public too (PortingConventions 2.2)."""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'XPath2', 'Processor') + os.sep

# DefaultDynamicContext.set_variable is public (DynamicContext); DefaultStaticContext's is protected
edit(R + r'Internal\DefaultStaticContext.cs', [
    ('        protected internal virtual void Set_variable(QName var, AnyType val)',
     '        public virtual void Set_variable(QName var, AnyType val)'),
    ('        protected internal virtual void Set_variable(QName var, ResultSequence val)',
     '        public virtual void Set_variable(QName var, ResultSequence val)'),
])
edit(R + 'DefaultDynamicContext.cs', [
    ('        protected internal override void Set_variable(', '        public override void Set_variable(', 'all'),
])
