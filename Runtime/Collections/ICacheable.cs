namespace OpusGrade.DailyCarry.Collections {

    /// <summary>
    /// Implement on Components managed by a Cache to receive lifecycle callbacks on pool transitions.
    /// </summary>
    public interface ICacheable {

        public void OnFetch();

        public void OnStash();

    }

}