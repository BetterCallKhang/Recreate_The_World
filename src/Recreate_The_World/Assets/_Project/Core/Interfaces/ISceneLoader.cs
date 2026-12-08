namespace Game.Core.Interfaces
{
    ///
    /// Interface trừu tượng hóa việc nạp scene để Game.Core không phụ thuộc engine.
    /// Lớp triển khai thực tế sẽ nằm ở tầng Unity (World/Bootstrap) khi tích hợp.
    ///
    public interface ISceneLoader
    {
        ///
        /// Nạp scene theo tên.
        ///
        /// <param name="sceneName">Tên scene cần mở.</param>
        void LoadScene(string sceneName);
    }
}
