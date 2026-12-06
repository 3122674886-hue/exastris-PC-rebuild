// UnityEngine.TilemapModule.dll (10 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine.Tilemaps
{
  // token 0x02000002
  public class ITilemap
  {
    // 0x04000001
    UnityEngine.Tilemaps.ITilemap s_Instance;
    // 0x04000002
    UnityEngine.Tilemaps.Tilemap m_Tilemap;
    // 0x06000001  slot 65535  RVA 0x04F46634
    internal void .ctor();
    // 0x06000002  slot 65535  RVA 0x04F4663C
    public void RefreshTile(UnityEngine.Vector3Int position);
    // 0x06000003  slot 65535  RVA 0x04F466B0
    private static UnityEngine.Tilemaps.ITilemap CreateInstance();
  }
}

  // token 0x02000004
  public sealed enum ColliderType
  {
    // 0x04000009
    int value__;
    // 0x0400000A
    ColliderType None;
    // 0x0400000B
    ColliderType Sprite;
    // 0x0400000C
    ColliderType Grid;
  }

namespace UnityEngine.Tilemaps
{
  // token 0x02000003
  public class Tile : UnityEngine.Tilemaps.TileBase
  {
    // 0x04000003
    UnityEngine.Sprite m_Sprite;
    // 0x04000004
    UnityEngine.Color m_Color;
    // 0x04000005
    UnityEngine.Matrix4x4 m_Transform;
    // 0x04000006
    UnityEngine.GameObject m_InstancedGameObject;
    // 0x04000007
    UnityEngine.Tilemaps.TileFlags m_Flags;
    // 0x04000008
    ColliderType m_ColliderType;
    // 0x06000004  slot 65535  RVA 0x04F4671C
    public UnityEngine.Sprite get_sprite();
    // 0x06000005  slot 65535  RVA 0x04F46724
    public void set_sprite(UnityEngine.Sprite value);
    // 0x06000006  slot 65535  RVA 0x04F4672C
    public UnityEngine.Color get_color();
    // 0x06000007  slot 65535  RVA 0x04F46738
    public void set_color(UnityEngine.Color value);
    // 0x06000008  slot 65535  RVA 0x04F46744
    public UnityEngine.Matrix4x4 get_transform();
    // 0x06000009  slot 65535  RVA 0x04F46758
    public void set_transform(UnityEngine.Matrix4x4 value);
    // 0x0600000A  slot 65535  RVA 0x04F4676C
    public UnityEngine.GameObject get_gameObject();
    // 0x0600000B  slot 65535  RVA 0x04F46774
    public void set_gameObject(UnityEngine.GameObject value);
    // 0x0600000C  slot 65535  RVA 0x04F4677C
    public UnityEngine.Tilemaps.TileFlags get_flags();
    // 0x0600000D  slot 65535  RVA 0x04F46784
    public void set_flags(UnityEngine.Tilemaps.TileFlags value);
    // 0x0600000E  slot 65535  RVA 0x04F4678C
    public ColliderType get_colliderType();
    // 0x0600000F  slot 65535  RVA 0x04F46794
    public void set_colliderType(ColliderType value);
    // 0x06000010  slot 5  RVA 0x04F4679C
    public virtual void GetTileData(UnityEngine.Vector3Int position, UnityEngine.Tilemaps.ITilemap tilemap, UnityEngine.Tilemaps.TileData tileData);
    // 0x06000011  slot 65535  RVA 0x04F46828
    public void .ctor();
    // 0x17000001
    public T sprite { get; set; }
    // 0x17000002
    public T color { get; set; }
    // 0x17000003
    public T transform { get; set; }
    // 0x17000004
    public T gameObject { get; set; }
    // 0x17000005
    public T flags { get; set; }
    // 0x17000006
    public T colliderType { get; set; }
  }
}

namespace UnityEngine.Tilemaps
{
  // token 0x02000005
  public interface TileBase : UnityEngine.ScriptableObject
  {
    // 0x06000012  slot 4  RVA 0x04F468A4
    public virtual void RefreshTile(UnityEngine.Vector3Int position, UnityEngine.Tilemaps.ITilemap tilemap);
    // 0x06000013  slot 5  RVA 0x04F468C0
    public virtual void GetTileData(UnityEngine.Vector3Int position, UnityEngine.Tilemaps.ITilemap tilemap, UnityEngine.Tilemaps.TileData tileData);
    // 0x06000014  slot 65535  RVA 0x04F468C4
    private UnityEngine.Tilemaps.TileData GetTileDataNoRef(UnityEngine.Vector3Int position, UnityEngine.Tilemaps.ITilemap tilemap);
    // 0x06000015  slot 6  RVA 0x04F46948
    public virtual bool GetTileAnimationData(UnityEngine.Vector3Int position, UnityEngine.Tilemaps.ITilemap tilemap, UnityEngine.Tilemaps.TileAnimationData tileAnimationData);
    // 0x06000016  slot 65535  RVA 0x04F46950
    private UnityEngine.Tilemaps.TileAnimationData GetTileAnimationDataNoRef(UnityEngine.Vector3Int position, UnityEngine.Tilemaps.ITilemap tilemap);
    // 0x06000017  slot 7  RVA 0x04F46984
    public virtual bool StartUp(UnityEngine.Vector3Int position, UnityEngine.Tilemaps.ITilemap tilemap, UnityEngine.GameObject go);
    // 0x06000018  slot 65535  RVA 0x04F4689C
    protected void .ctor();
  }
}

namespace UnityEngine.Tilemaps
{
  // token 0x02000006
  public sealed class Tilemap : UnityEngine.GridLayout
  {
    // 0x06000019  slot 65535  RVA 0x04F46658
    public void RefreshTile(UnityEngine.Vector3Int position);
    // 0x0600001A  slot 65535  RVA 0x04F4698C
    private void RefreshTile_Injected(UnityEngine.Vector3Int position);
  }
}

namespace UnityEngine.Tilemaps
{
  // token 0x02000007
  public sealed enum TileFlags
  {
    // 0x0400000D
    int value__;
    // 0x0400000E
    UnityEngine.Tilemaps.TileFlags None;
    // 0x0400000F
    UnityEngine.Tilemaps.TileFlags LockColor;
    // 0x04000010
    UnityEngine.Tilemaps.TileFlags LockTransform;
    // 0x04000011
    UnityEngine.Tilemaps.TileFlags InstantiateGameObjectRuntimeOnly;
    // 0x04000012
    UnityEngine.Tilemaps.TileFlags LockAll;
  }
}

namespace UnityEngine.Tilemaps
{
  // token 0x02000008
  public sealed class TilemapRenderer : UnityEngine.Renderer
  {
    // 0x0600001B  slot 65535  RVA 0x04F469DC
    internal void RegisterSpriteAtlasRegistered();
    // 0x0600001C  slot 65535  RVA 0x04F46A98
    internal void UnregisterSpriteAtlasRegistered();
    // 0x0600001D  slot 65535  RVA 0x04F46B54
    internal void OnSpriteAtlasRegistered(UnityEngine.U2D.SpriteAtlas atlas);
  }
}

namespace UnityEngine.Tilemaps
{
  // token 0x02000009
  public sealed struct TileData
  {
    // 0x04000013
    UnityEngine.Sprite m_Sprite;
    // 0x04000014
    UnityEngine.Color m_Color;
    // 0x04000015
    UnityEngine.Matrix4x4 m_Transform;
    // 0x04000016
    UnityEngine.GameObject m_GameObject;
    // 0x04000017
    UnityEngine.Tilemaps.TileFlags m_Flags;
    // 0x04000018
    ColliderType m_ColliderType;
    // 0x0600001E  slot 65535  RVA 0x04F467E0
    public void set_sprite(UnityEngine.Sprite value);
    // 0x0600001F  slot 65535  RVA 0x04F467E8
    public void set_color(UnityEngine.Color value);
    // 0x06000020  slot 65535  RVA 0x04F467F4
    public void set_transform(UnityEngine.Matrix4x4 value);
    // 0x06000021  slot 65535  RVA 0x04F46810
    public void set_gameObject(UnityEngine.GameObject value);
    // 0x06000022  slot 65535  RVA 0x04F46818
    public void set_flags(UnityEngine.Tilemaps.TileFlags value);
    // 0x06000023  slot 65535  RVA 0x04F46820
    public void set_colliderType(ColliderType value);
    // 0x17000007
    public void sprite { get; set; }
    // 0x17000008
    public void color { get; set; }
    // 0x17000009
    public void transform { get; set; }
    // 0x1700000A
    public void gameObject { get; set; }
    // 0x1700000B
    public void flags { get; set; }
    // 0x1700000C
    public void colliderType { get; set; }
  }
}

namespace UnityEngine.Tilemaps
{
  // token 0x0200000A
  public sealed struct TileAnimationData
  {
    // 0x04000019
    UnityEngine.Sprite[] m_AnimatedSprites;
    // 0x0400001A
    float m_AnimationSpeed;
    // 0x0400001B
    float m_AnimationStartTime;
  }
}