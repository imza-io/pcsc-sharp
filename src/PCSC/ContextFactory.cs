using System;

namespace PCSC
{
    /// <summary>
    /// Smart card context factory
    /// </summary>
    public class ContextFactory : IContextFactory
    {
#pragma warning disable IDE1006 // Naming Styles
        private static readonly Lazy<IContextFactory> _instance = new Lazy<IContextFactory>(() => new ContextFactory());
#pragma warning restore IDE1006 // Naming Styles

        /// <summary>
        /// Default factory instance.
        /// </summary>
        public static IContextFactory Instance => _instance.Value;

        /// <summary>
        /// Create and establish a new smart card context.
        /// </summary>
        /// <param name="scope">Scope of the establishment. This can either be a local or remote connection.</param>
        /// <returns>A new established smart card context</returns>
        public ISCardContext Establish(SCardScope scope) {
            var context = new SCardContext();
            context.Establish(scope);
            return context;
        }
    }
}
