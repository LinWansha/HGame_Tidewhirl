namespace Tidewhirl
{
    // Host coordinates in pixels. Text and illustrations are pre-rendered from SVG.
    public interface IPort
    {
        void Draw(string id, float x, float y, float w, float h, uint rgba, float rotation);
        void Sound(string id);
        int Read(string key, int fallback);
        void Save(string key, int value);
        void Link(string url);
    }
}
