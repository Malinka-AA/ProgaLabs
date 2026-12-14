using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace Lab4.Iterator;

public class Playlist : IEnumerable<string>
{
    private readonly List<string> _tracks;

    public Playlist(List<string> tracks)
    {
        _tracks = new List<string>(tracks);
    }

    public IEnumerator<string> GetEnumerator()
    {
        return new TrackIterator(_tracks);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
