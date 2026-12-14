using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections;

namespace Lab4.Iterator;

public class TrackIterator : IEnumerator<string>
{
    private readonly List<string> _tracks;
    private int _index = -1;

    public TrackIterator(List<string> tracks)
    {
        _tracks = new List<string>(tracks);
    }

    public string Current
    {
        get
        {
            if (_index < 0 || _index >= _tracks.Count)
            {
                throw new InvalidOperationException();
            }

            return _tracks[_index];
        }
    }

    object IEnumerator.Current
    {
        get { return Current; }
    }

    public bool MoveNext()
    {
        if (_index < _tracks.Count)
        {
            _index++;
        }

        return _index < _tracks.Count;
    }

    public void Reset()
    {
        _index = -1;
    }

    public void Dispose() { }
}
