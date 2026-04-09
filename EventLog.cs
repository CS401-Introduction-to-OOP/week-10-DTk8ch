using System.Collections;
using System.Collections.Generic;

class EventLog : IEnumerable<PartyEvent>
{
    private List<PartyEvent> _events = new List<PartyEvent>();

    public void Add(PartyEvent partyEvent)
    {
        _events.Add(partyEvent);
    }

    public IEnumerator<PartyEvent> GetEnumerator()
    {
        for (int i = 0; i < _events.Count; i++)
        {
            yield return _events[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public IEnumerable<PartyEvent> GetEventsByType(EventType type)
    {
        for (int i = 0; i < _events.Count; i++)
        {
            if (_events[i].Type == type)
            {
                yield return _events[i];
            }
        }
    }

    public IEnumerable<PartyEvent> GetLastEvents(int count)
    {
        int start = _events.Count - count;
        if (start < 0)
        {
            start = 0;
        }

        for (int i = start; i < _events.Count; i++)
        {
            yield return _events[i];
        }
    }
}
